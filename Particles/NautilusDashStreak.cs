namespace CalamityFables.Particles
{
    public class NautilusDashStreak : Particle
    {
        public override string Texture => "CalamityFables/Particles/DrainLine";
        public override bool UseCustomDraw => true;
        public override bool SetLifetime => true;

        public NautilusDashStreak(Vector2 position, Vector2 velocity, float thickness, int lifetime)
        {
            Position = position;
            Scale = thickness;
            Velocity = velocity;
            Rotation = Velocity.ToRotation() - MathHelper.PiOver2;
            Color = Color.BurlyWood;
            Lifetime = lifetime;
        }

        public override void Update()
        {
            Velocity *= 0.95f - 0.3f * LifetimeCompletion;
        }

        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;

            float lenght = (float)Math.Pow(Utils.GetLerpValue(0f, 6f, Velocity.Length()), 0.8f) * 50f / (float)(tex.Height - 8);
            Vector2 scale = new Vector2(Scale, lenght);


            Vector2 origin = new Vector2(tex.Width / 2f, 0);

            Rectangle topEndFrame = new Rectangle(0, 0, tex.Width, 4);
            Rectangle centerFrame = new Rectangle(0, 4, tex.Width, tex.Height - 8);
            Rectangle bottomEndFrame = new Rectangle(0, tex.Height - 4, tex.Width, 4);

            Color lightColor = Color.MultiplyRGB(Lighting.GetColor(Position.ToTileCoordinates())) * (1 - LifetimeCompletion);

            spriteBatch.Draw(tex, Position - basePosition, topEndFrame, lightColor, Rotation, origin, Scale, SpriteEffects.None, 0);
            spriteBatch.Draw(tex, Position + Velocity.SafeNormalize(Vector2.UnitX) * 4f * Scale - basePosition, centerFrame, lightColor, Rotation, origin, scale, SpriteEffects.None, 0);
            spriteBatch.Draw(tex, Position + Velocity.SafeNormalize(Vector2.UnitX) * (4f * Scale + lenght * (tex.Height - 8)) - basePosition, bottomEndFrame, lightColor, Rotation, origin, Scale, SpriteEffects.None, 0);

        }
    }
}
