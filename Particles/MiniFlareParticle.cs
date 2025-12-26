namespace CalamityFables.Particles
{
    public class MiniFlareParticle : Particle
    {
        public override string Texture => "CalamityFables/Particles/MicroBloom";
        public override int FrameVariants => 2;
        public override bool UseAdditiveBlend => true;

        public float Opacity;
        private Color ColorFire;
        private Color ColorFade;
        private bool Lighted;

        public MiniFlareParticle(Vector2 position, Vector2 speed, Color colorFire, Color colorFade, float scale = 1f, float opacity = 1f, bool lighted = false)
        {
            Position = position;
            Scale = scale;
            ColorFire = colorFire;
            ColorFade = colorFade;
            Opacity = opacity;
            Velocity = speed;
            Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            Lighted = lighted;
            Variant = Main.rand.Next(2);
        }

        public override void Update()
        {
            /*Opacity *= 0.96f;
            Color = Color.White * Opacity;
            Lighting.AddLight(Position, Color.DodgerBlue.ToVector3());
            Velocity *= 0.9f;
            if (Velocity.Length() <= 0.01f)
                ParticleHandler.RemoveParticle(this);*/

            Velocity *= 0.85f;

            if (Opacity > 90)
            {
                if (!Lighted)
                    Lighting.AddLight(Position, Color.ToVector3() * 0.1f);
                Scale += 0.01f;
                Opacity -= 3;
            }
            else
            {
                Scale *= 0.975f;
                Opacity -= 2;
            }
            if (Opacity < 0)
                Kill();

            Color = Color.Lerp(ColorFire, ColorFade, MathHelper.Clamp((float)((255 - Opacity) - 100) / 80, 0f, 1f)) * (Opacity / 255f);
            if (Lighted)
                Color = Color.MultiplyRGBA(Lighting.GetColor(Position.ToTileCoordinates()));
        }

        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            spriteBatch.Draw(tex, Position - basePosition, null, Color * Opacity, Rotation, tex.Size() / 2f, Scale, SpriteEffects.None, 0);
        }
    }
}
