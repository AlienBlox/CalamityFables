namespace CalamityFables.Particles
{
    public class SandScourgeSmoke : Particle
    {
        public override string Texture => AssetDirectory.Particles + "MediumSmoke";

        internal int alpha;
        private Color ColorFire;
        private Color ColorFade;
        private Color ColorEnd;
        private float Spin;
        private bool Lighted;

        public override int FrameVariants => 3;

        public SandScourgeSmoke(Vector2 position, Vector2 velocity, Color colorFire, Color colorFade, Color colorEnd, float scale, float rotationSpeed = 0f, bool lighted = false)
        {
            Position = position;
            Velocity = velocity;
            ColorFire = colorFire;
            ColorFade = colorFade;
            ColorEnd = colorEnd;
            Scale = scale;
            alpha = Main.rand.Next(60);
            Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            Spin = rotationSpeed;
            Lighted = lighted;
            Variant = Main.rand.Next(3);
        }

        public override void Update()
        {
            Rotation += Spin * ((Velocity.X > 0) ? 1f : -1f);

            if (Math.Abs(Velocity.X) > 7)
                Velocity.X *= 0.85f;
            else
                Velocity.X *= 0.92f;

            //Fly up
            if (Velocity.Y > -2)
                Velocity.Y -= 0.05f;
            if (Velocity.Y > 3.5f)
                Velocity.Y = 3.5f;
            else
                Velocity.Y *= 0.95f;

            if (alpha > 100)
            {
                Scale += 0.01f;
                alpha += 2;
            }

            else
            {
                Lighting.AddLight(Position, Color.ToVector3() * 0.1f);
                Scale *= 0.985f;
                alpha += 4;
            }

            if (alpha >= 255)
                Kill();

            //Shifts from the fire color to the gray color
            if (alpha < 80)
                Color = Color.Lerp(ColorFire, ColorFade, alpha / 80f);
            else if (alpha < 140)
                Color = Color.Lerp(ColorFade, ColorEnd, (alpha - 80) / 60f);
            else
                Color = ColorEnd;

            Color.A = (byte)alpha;
            Color *= (255 - alpha) / 255f; //Fades with alpha

            if (Lighted)
                Color = Color.MultiplyRGBA(Lighting.GetColor(Position.ToTileCoordinates()));
        }
    }
}
