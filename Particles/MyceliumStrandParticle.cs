namespace CalamityFables.Particles
{
    public class MyceliumStrandParticle : Particle
    {
        public override bool SetLifetime => true;
        public override string Texture => "CalamityFables/Particles/MyceliumStrand";
        public override bool UseCustomDraw => true;
        public override int FrameVariants => 7;

        public float opacity = 1f;

        public MyceliumStrandParticle(Vector2 position)
        {
            Position = position;
            Scale = Main.rand.NextFloat(0.6f, 0.9f);
            Color = Color.White;
            Velocity = -Vector2.UnitY.RotatedByRandom(MathHelper.PiOver4) * Main.rand.NextFloat(1.4f, 3.2f);
            Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            Lifetime = Main.rand.Next(40, 60);
            Variant = Main.rand.Next(FrameVariants);
        }

        public override void Update()
        {
            Rotation += Velocity.X.NonZeroSign() * 0.02f;

            if (LifetimeCompletion > 0.2f)
                Scale *= 0.99f;


            if (LifetimeCompletion > 0.26f && LifetimeCompletion < 0.8f)
            {
                Velocity *= 0.96f;
            }

            if (LifetimeCompletion > 0.7f)
            {
                opacity = 1 - (LifetimeCompletion - 0.7f) / 0.3f;
            }

            Velocity.Y += 0.01f + LifetimeCompletion * 0.01f;
            Velocity.X += 0.02f + LifetimeCompletion * 0.03f;
        }

        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            Texture2D baseTex = ParticleHandler.GetTexture(Type);
            Texture2D bloomTex = ModContent.Request<Texture2D>(Texture + "Bloom").Value;
            Rectangle frame = baseTex.Frame(1, 7, 0, Variant);
            Color lightColor = Lighting.GetColor(Position.ToTileCoordinates());

            spriteBatch.Draw(baseTex, Position - basePosition, frame, lightColor.MultiplyRGBA(Color.White) * opacity, Rotation, frame.Size() * 0.5f, Scale, 0, 0);

            Color bloomColor = lightColor.MultiplyRGBA(Color.White with { A = 0 });
            spriteBatch.Draw(bloomTex, Position - basePosition, frame, bloomColor * opacity * 0.5f, Rotation, frame.Size() * 0.5f, Scale, 0, 0);
        }
    }
}




