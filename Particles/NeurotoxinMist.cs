using CalamityFables.Content.Items.EarlyGameMisc;

namespace CalamityFables.Particles
{
    public class NeurotoxinMist : LingeringExplosionSmoke
    {
        public NeurotoxinMist(Vector2 position, Vector2 velocity, Color colorFire, Color colorFade, float scale, float rotationSpeed = 0, bool lighted = false) : base(position, velocity, colorFire, colorFade, scale, rotationSpeed, lighted)
        {
        }

        public NeurotoxinMist(Vector2 position, Vector2 velocity, Color colorFire, Color colorFade, Color colorEnd, float scale, float rotationSpeed = 0, bool lighted = false) : base(position, velocity, colorFire, colorFade, colorEnd, scale, rotationSpeed, lighted)
        {
        }

        public override void Update()
        {
            base.Update();

            if (Main.rand.NextFloat() < (1 / 16f) * (0.3f + 0.7f * (1 - (base.alpha / 255f))))
            {
                Dust sparks = Dust.NewDustPerfect(Position + Main.rand.NextVector2Circular(10f, 10f) * Scale, ModContent.DustType<BlowpipeNeurotoxinDust>(), Main.rand.NextVector2CircularEdge(10f, 10f));
                sparks.velocity = Main.rand.NextVector2Circular(1f, 1f);
                sparks.noGravity = true;
                sparks.customData = Color.DodgerBlue;
                sparks.scale = Main.rand.NextFloat(0.5f, 0.75f);
                Color unAlphaColor = Color.Lerp(Color * (255 / (float)Color.A), Color.Turquoise, 0.7f);
                sparks.color = Color.Lerp(Color.White, unAlphaColor, 0.5f + 0.5f * Main.rand.NextFloat());
                sparks.alpha = Main.rand.Next(110);
            }

        }
    }
}
