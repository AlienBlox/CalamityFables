using CalamityFables.Content.Boss.MushroomCrabBoss;

namespace CalamityFables.Particles
{
    public class ShineFlashParticle : Particle, IDrawPixelated
    {
        public override string Texture => AssetDirectory.Particles + "ThinEndedLine";
        public override bool UseCustomDraw => true;
        public override bool SetLifetime => true;

        public bool Pixelated { get; set; }
        public ShineFlashParticle(Vector2 position, Color color, float scale, int lifetime = 20)
        {
            Position = position;
            Color = color;
            Velocity = Vector2.Zero;
            Scale = scale;
            Rotation = 0;
            Lifetime = lifetime;
        }

        public override void Update()
        {
            Rotation += Rotation.NonZeroSign() * LifetimeCompletion * 0.05f;
        }

        public DrawhookLayer layer => DrawhookLayer.AboveNPCs;
        public bool ShoulDrawPixelated => Pixelated;
        public void DrawPixelated(SpriteBatch spriteBatch)
        {
            DrawFlash(spriteBatch, Main.screenPosition);
        }
        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            if (!Pixelated)
                DrawFlash(spriteBatch, basePosition);
        }


        public void DrawFlash(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            Texture2D tex = ParticleHandler.GetTexture(Type);
            Vector2 origin = tex.Size() / 2f;
            Vector2 scale = new Vector2(0.8f, 1.4f);
            Vector2 position = Position - basePosition;

            scale *= 0.2f + 0.8f * MathF.Pow(LifetimeCompletion, 0.75f);
            scale.X *= MathF.Pow(1 - LifetimeCompletion, 0.5f);

            scale *= Utils.GetLerpValue(1f, 0.65f, LifetimeCompletion, true);

            if (Pixelated)
            {
                scale *= 0.5f;
                position *= 0.5f;
            }


            Texture2D bloomTexture = AssetDirectory.CommonTextures.BloomCircle.Value;
            float bloomOpacity = MathF.Pow(1 - LifetimeCompletion, 0.7f);
            spriteBatch.Draw(bloomTexture, position, null, Color with { A = 0 } * bloomOpacity, 0f, bloomTexture.Size() / 2f, Scale * 0.5f, 0, 0);

            for (int i = 0; i < 2; i++)
            {
                Color color = i == 0 ? Color * 0.6f : Color.White;
                if (i == 0)
                    color *= MathF.Pow(1 - LifetimeCompletion, 0.5f);
                else
                    color *= MathF.Pow(1 - LifetimeCompletion, 0.3f);

                float scaleMult = (1 - i * 0.44f) * Scale;

                for (int r = 0; r < 2; r++)
                {
                    spriteBatch.Draw(tex, position, null, color with { A = 0 }, Rotation + r * MathHelper.PiOver2, origin, scale * scaleMult, 0, 0);
                }
            }
        }
    }
}
