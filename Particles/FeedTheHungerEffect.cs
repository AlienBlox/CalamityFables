namespace CalamityFables.Particles
{
    public class FeedTheHungerEffect : Particle
    {
        public override string Texture => "CalamityFables/Particles/FeedTheHungerSplat";
        public override bool UseCustomDraw => true;
        public override bool SetLifetime => true;


        public FeedTheHungerEffect(Vector2 position)
        {
            Position = position;
            Velocity = Vector2.Zero;
            Color = Color.White;

            Rotation = Main.rand.NextFloat(-0.3f, 0.3f);
            Scale = 1.2f;

            Lifetime = 40;
        }

        public override void Update()
        {
            Scale = 1f + 0.3f * MathF.Pow(Utils.GetLerpValue(0.3f, 0f, LifetimeCompletion, true), 3);
            Rotation += 0.05f * MathF.Pow(Utils.GetLerpValue(0.4f, 0f, LifetimeCompletion, true), 3) * Rotation.NonZeroSign();
        }

        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            Texture2D splatTex = ParticleHandler.GetTexture(Type);
            Texture2D topTeeth = ModContent.Request<Texture2D>("CalamityFables/Particles/FeedTheHungerTopTeeth").Value;
            Texture2D botTeeth = ModContent.Request<Texture2D>("CalamityFables/Particles/FeedTheHungerBottomTeeth").Value;

            Vector2 origin = splatTex.Size() / 2f;
            float opacity = Utils.GetLerpValue(1f, 0.8f, LifetimeCompletion, true) * Utils.GetLerpValue(0f, 0.1f, LifetimeCompletion, true);

            Vector2 jawDisplacementUnit = Vector2.UnitY.RotatedBy(Rotation) * Scale;

            Color drawColor = Color;

            //Fades less in red
            drawColor.R = (byte)(drawColor.R * Math.Pow(opacity, 0.8f));
            drawColor.G = (byte)(drawColor.G * Math.Pow(opacity, 2f));
            drawColor.B = (byte)(drawColor.B * Math.Pow(opacity, 2f));
            drawColor.A = (byte)(drawColor.A * opacity);

            jawDisplacementUnit *= MathF.Pow(Utils.GetLerpValue(0.8f, 0f, LifetimeCompletion, true), 4f) * 14f;


            spriteBatch.Draw(splatTex, Position - basePosition, null, drawColor * opacity * 0.2f, Rotation, origin, MathF.Pow(Scale, 3f), SpriteEffects.None, 0);
            spriteBatch.Draw(splatTex, Position - basePosition, null, drawColor * opacity, Rotation, origin, Scale, SpriteEffects.None, 0);

            
            spriteBatch.Draw(botTeeth, Position + jawDisplacementUnit - basePosition, null, drawColor, Rotation * 1.02f, origin, Scale * 1.1f, SpriteEffects.None, 0);
            spriteBatch.Draw(topTeeth, Position - jawDisplacementUnit - basePosition, null, drawColor, Rotation * 1.02f, origin, Scale * 1.1f, SpriteEffects.None, 0);


            spriteBatch.Draw(botTeeth, Position + jawDisplacementUnit - basePosition, null, drawColor * 0.4f, Rotation * 1.02f, origin, MathF.Pow(Scale, 3f) * 1.1f, SpriteEffects.None, 0);
            spriteBatch.Draw(topTeeth, Position - jawDisplacementUnit - basePosition, null, drawColor * 0.4f, Rotation * 1.02f, origin, MathF.Pow(Scale, 3f) * 1.1f, SpriteEffects.None, 0);
        }
    }
}
