using CalamityFables.Content.Items.EarlyGameMisc;

namespace CalamityFables.Particles
{
    public class RefreshingMist : LingeringExplosionSmoke
    {
        public float dustSpawnRate;

        public RefreshingMist(Vector2 position, Vector2 velocity, Color colorFire, Color colorFade, float scale, float rotationSpeed = 0, bool lighted = false, float dustSpawnRate = 1 / 16f) : base(position, velocity, colorFire, colorFade, scale, rotationSpeed, lighted)
        {
            this.dustSpawnRate = dustSpawnRate;
        }

        public RefreshingMist(Vector2 position, Vector2 velocity, Color colorFire, Color colorFade, Color colorEnd, float scale, float rotationSpeed = 0, bool lighted = false, float dustSpawnRate = 1 / 16f) : base(position, velocity, colorFire, colorFade, colorEnd, scale, rotationSpeed, lighted)
        {
            this.dustSpawnRate = dustSpawnRate;
        }

        public override void Update()
        {
            base.Update();

            if (Main.rand.NextFloat() < dustSpawnRate * (0.3f + 0.7f * (1 - (base.alpha / 255f))))
            {
                Dust sparks = Dust.NewDustPerfect(Position + Main.rand.NextVector2Circular(10f, 10f) * Scale, ModContent.DustType<BlowpipeHealingMistDust>(), Main.rand.NextVector2CircularEdge(10f, 10f));
                sparks.velocity = Main.rand.NextVector2Circular(1f, 1f);
                sparks.noGravity = true;
                sparks.customData = Color.DodgerBlue;
                sparks.scale = Main.rand.NextFloat(1.5f, 2.75f);
                Color unAlphaColor = Color.Lerp(Color * (255 / (float)Color.A), Main.rand.NextBool() ? Color.MediumSpringGreen : Color.Turquoise, 0.7f);
                sparks.color = Color.Lerp(Color.White, unAlphaColor, 0.5f + 0.5f * Main.rand.NextFloat());
                sparks.alpha = Main.rand.Next(110);
            }

        }
    }
}
