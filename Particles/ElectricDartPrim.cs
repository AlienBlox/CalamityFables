using static CalamityFables.Helpers.FablesUtils;

namespace CalamityFables.Particles
{
    public class ElectricDartPrim : Particle, IDrawPixelated
    {
        public DrawhookLayer layer => DrawhookLayer.AboveNPCs;

        public override string Texture => AssetDirectory.Invisible;
        public override bool SetLifetime => true;

        public float thickness;
        internal PrimitiveTrail TrailDrawer;
        private List<Vector2> cache;
        private static Color colorMult;

        public Color mainColor;
        public Color outlineColorMult;

        public int spergTimeMin;
        public int spergTimeMax;
        public float maxSpergAngle;

        private int spergTimer;

        public ElectricDartPrim(Vector2 position, Vector2 velocity, Color color, Color outline, int spergTimeMin = 5, int spergTimeMax = 15, float maxSpergAngle = MathHelper.PiOver4, float lineThickness = 2f, int lifetime = 0)
        {
            Position = position;
            Velocity = velocity;
            mainColor = color;
            outlineColorMult = outline;
            Scale = lineThickness;
            Lifetime = lifetime == 0 ? Main.rand.Next(10, 20) : lifetime;

            this.spergTimeMin = spergTimeMin;
            this.spergTimeMax = spergTimeMax;
            this.maxSpergAngle = maxSpergAngle;

            spergTimer = Main.rand.Next(spergTimeMin, spergTimeMax);
        }

        public override void Update()
        {
            if (Time == 1)
            {
                Time = 2;
                for (int i = 0; i < 30; i++)
                    Update();
            }

            ManageCache();
            ManageTrail();

            spergTimer--;
            if (spergTimer <= 0)
            {
                spergTimer = Main.rand.Next(spergTimeMin, spergTimeMax);
                Velocity = Velocity.RotatedByRandom(maxSpergAngle);
            }

            if (LifetimeCompletion > 0.7f)
                Velocity *= 0.98f;
        }

        public void ManageCache()
        {
            //Initialize the cache
            if (cache == null)
            {
                cache = new List<Vector2>();
                for (int i = 0; i < 50; i++)
                    cache.Add(Position);
            }

            cache.Add(Position);

            while (cache.Count > 50)
                cache.RemoveAt(0);
        }

        public virtual void ManageTrail()
        {
            TrailDrawer = TrailDrawer ?? new PrimitiveTrail(30, TrailWidth, TrailColor);
            TrailDrawer.SetPositionsSmart(cache, Position, RigidPointRetreivalFunction);
            TrailDrawer.NextPosition = Position + Velocity;
        }

        private Color TrailColor(float factor)
        {
            Color color = Color.Lerp(Color.White, mainColor, (float)Math.Pow(LifetimeCompletion, 0.76f));
            return colorMult.MultiplyRGBA(color);
        }

        private float TrailWidth(float factor)
        {
            return 0.5f + Scale * (float)Math.Pow(1 - LifetimeCompletion, 0.7f);
        }


        public void DrawPixelated(SpriteBatch spriteBatch)
        {
            colorMult = outlineColorMult with { A = 0 };
            for (int i = 0; i < 4; i++)
            {
                TrailDrawer?.Render(null, -Main.screenPosition + (i / 4f * MathHelper.TwoPi).ToRotationVector2() * 2f);
            }

            colorMult = Color.White with { A = (byte)(200 * Math.Pow(1 - LifetimeCompletion, 4f)) };
            TrailDrawer?.Render(null, -Main.screenPosition);
        }
    }
}
