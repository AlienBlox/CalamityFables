namespace CalamityFables.Particles
{
    public class SignathionShotgunChargeDust : Particle
    {
        public override string Texture => "CalamityFables/Particles/FakeDust";
        public override bool UseCustomDraw => true;
        public override bool SetLifetime => true;
        public override int FrameVariants => 3;

        public Vector2 Magnet;
        public Color StartColor;
        public Color EndColor;
        public byte Alpha;
        public float MagnetStrentgh;
        public float Acceleration;

        public SignathionShotgunChargeDust(Vector2 position, Vector2 velocity, Vector2 homePoint, float scale, Color colorStart, Color colorEnd, int lifetime, byte alpha = 255, float magnetStrentgh = 0.03f, float acceleration = 0f)
        {
            Position = position;
            Velocity = velocity;
            Scale = scale;
            Magnet = homePoint;

            Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            StartColor = colorStart;
            EndColor = colorEnd;
            Color = colorStart;
            Lifetime = lifetime;
            Alpha = alpha;
            MagnetStrentgh = magnetStrentgh;
            Acceleration = acceleration;

            Variant = Main.rand.Next(3);
        }

        public override void Update()
        {
            Velocity = Vector2.Lerp(Velocity, Position.DirectionTo(Magnet) * Velocity.Length(), MagnetStrentgh);
            Velocity *= 1 + Acceleration;

            Color = Color.Lerp(StartColor, EndColor, LifetimeCompletion) * (float)Math.Pow(LifetimeCompletion, 0.3f);
            Lighting.AddLight(Position, Color.ToVector3() * 0.2f);

            Scale *= 0.955f;
        }

        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Texture2D bloomTexture = AssetDirectory.CommonTextures.BloomCircle.Value;

            Color color = Color;
            color.A = Alpha;

            Rectangle frame = new Rectangle(0, 6 * Variant, 6, 6);

            spriteBatch.Draw(tex, Position - basePosition, frame, color, Rotation, frame.Size() / 2, Scale, SpriteEffects.None, 0);
            spriteBatch.Draw(bloomTexture, Position - basePosition, null, color * 0.5f, Rotation, bloomTexture.Size() / 2, Scale * 0.1f, SpriteEffects.None, 0);


        }
    }
}
