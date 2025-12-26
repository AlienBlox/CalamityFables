namespace CalamityFables.Particles
{
    public class ExclamationMarkParticle : Particle
    {
        public float Opacity;
        public override string Texture => "CalamityFables/Particles/ExclamationMark";

        public override bool UseCustomDraw => true;
        public override bool SetLifetime => true;


        public ExclamationMarkParticle(Vector2 position, Vector2 velocity, float scale, float rotation)
        {
            Position = position;
            Velocity = velocity;
            Scale = scale;
            Opacity = 1f;
            Rotation = rotation;
            Lifetime = 25;
        }

        public override void Update()
        {
            float punch = (float)Math.Pow(1 - LifetimeCompletion, 2f);

            Velocity *= 0.91f;
            Opacity = 1 - (float)Math.Pow(LifetimeCompletion, 3f);
        }

        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            Texture2D sprite = ParticleHandler.GetTexture(Type);
            Vector2 size = Scale * (1 + (float)Math.Pow(1 - LifetimeCompletion, 3f) * 1.3f) * Vector2.One;
            size.Y *= 1f + 0.06f * -Velocity.Y;

            Vector2 origin = new Vector2(sprite.Width / 2, sprite.Height - 2);

            spriteBatch.Draw(sprite, Position - basePosition, null, Color.White * Opacity, Rotation, origin, size, 0, 0);
        }
    }
}
