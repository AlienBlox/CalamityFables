namespace CalamityFables.Particles
{
    public class LingeringMeatSmoke : LingeringExplosionSmoke
    {
        public LingeringMeatSmoke(Vector2 position, Vector2 velocity, Color colorFire, Color colorFade, float scale, float rotationSpeed = 0f, bool lighted = false) : base(position, velocity, colorFire, colorFade, scale, rotationSpeed, lighted)
        {
        }

        public LingeringMeatSmoke(Vector2 position, Vector2 velocity, Color colorFire, Color colorFade, Color colorEnd, float scale, float rotationSpeed = 0f, bool lighted = false) : base(position, velocity, colorFire, colorFade, colorEnd, scale, rotationSpeed, lighted)
        {
        }

        public override void Update()
        {
            base.Update();

            if (alpha < 80)
                Color = Color.Lerp(ColorFire, ColorFade, alpha / 80f);
            else if (alpha < 140)
                Color = Color.Lerp(ColorFade, ColorEnd, (alpha - 80) / 60f);
            else
                Color = ColorEnd;

            Color.A = (byte)alpha;
            //Color *= (255 - alpha) / 255f; //Fades with alpha

            if (Lighted)
                Color = Color.MultiplyRGBA(Lighting.GetColor(Position.ToTileCoordinates()));
        }
    }
}
