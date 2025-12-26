namespace CalamityFables.Particles
{
    public class NautilusOnomatopeiaParticle : Particle
    {
        public override string Texture => "CalamityFables/Particles/NautilusOnomatopeias";
        public override bool UseCustomDraw => true;
        public override bool SetLifetime => true;

        public Rectangle Frame;
        public float offsetOscillation ;
        public bool fadeIn = false;

        public NautilusOnomatopeiaParticle(Vector2 position, Vector2 velocity, int variant)
        {
            Position = position;
            Velocity = velocity;
            Color = Color.White;
            Scale = 1f;
            Lifetime = 80;

            if (variant == 2)
            {
                fadeIn = true;
                Lifetime = 100;
            }

            //Random notes
            if (variant == 3)
                variant += Main.rand.Next(4);
            Variant = variant;

            Frame = new Rectangle(0, 16 * Variant, 22, 14);

            //The last note is 1px taller
            if (variant == 6)
                Frame.Height += 2;

            offsetOscillation = Main.rand.NextFloat(MathHelper.TwoPi) * 0.2f;
        }

        public override void Update()
        {
            float oscillationStrenght = 1.2f;
            if (Variant == 2)
                oscillationStrenght *= 0.3f;
            if (Variant > 2)
                oscillationStrenght *= 0.8f;

            Position.Y += MathF.Sin(-Time * 0.1f + offsetOscillation) * oscillationStrenght;

            Color = Lighting.GetColor(Position.ToTileCoordinates());
            if (Color.GetBrightness() > 0.5f)
                Color = Color.White;
        }

        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            Texture2D dustTexture = ParticleHandler.GetTexture(Type);
            Color drawColor = Color;
            Vector2 drawScale = Vector2.One * Scale;

            if (LifetimeCompletion > 0.7f)
            {
                drawScale.Y *= MathF.Pow(Utils.GetLerpValue(1f, 0.7f, LifetimeCompletion, true), 0.5f);
            }

            if (fadeIn && LifetimeCompletion < 0.2f)
                drawColor *= Utils.GetLerpValue(0f, 0.2f, LifetimeCompletion, true);

            spriteBatch.Draw(dustTexture, Position - basePosition, Frame, drawColor, Rotation, Frame.Size() / 2f, drawScale, SpriteEffects.None, 0);
        }
    }
}
