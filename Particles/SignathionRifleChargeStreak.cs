namespace CalamityFables.Particles
{
    public class SignathionRifleChargeStreak : Particle
    {
        public override string Texture => "CalamityFables/Particles/DrainLineBloom";
        public override bool UseAdditiveBlend => true;
        public override bool UseCustomDraw => true;
        public override bool SetLifetime => true;

        public Vector2 StartDestination;
        public Vector2 FinalDestination;
        public Color StartColor;
        public Color EndColor;

        public SignathionRifleChargeStreak(Vector2 startPosition, Vector2 endPosition, float thickness, Color colorStart, Color colorEnd, int lifetime)
        {
            StartDestination = startPosition;
            FinalDestination = endPosition;
            Scale = thickness;
            Velocity = Vector2.Zero;

            Vector2 fullVector = (endPosition - startPosition);
            Rotation = fullVector.ToRotation();
            StartColor = colorStart;
            EndColor = colorEnd;
            Color = colorStart;
            Lifetime = lifetime;
        }

        public override void Update()
        {
            Position = Vector2.Lerp(StartDestination, FinalDestination, (float)Math.Pow(LifetimeCompletion, 0.5f));

            Color = Color.Lerp(StartColor, EndColor, LifetimeCompletion);
            Lighting.AddLight(Position, Color.ToVector3() * 0.2f);
        }

        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;

            float lenght = (Position - Vector2.Lerp(StartDestination, FinalDestination, (float)Math.Pow(LifetimeCompletion, 1.7f))).Length() / tex.Height;
            Vector2 scale = new Vector2(Scale, lenght);

            Vector2 origin = new Vector2(tex.Width / 2f, tex.Height);

            spriteBatch.Draw(tex, Position - basePosition, null, Color, Rotation - MathHelper.PiOver2, origin, scale, SpriteEffects.None, 0);

        }
    }
}
