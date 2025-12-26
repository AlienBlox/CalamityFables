using CalamityFables.Content.Boss.MushroomCrabBoss;

namespace CalamityFables.Particles
{
    public class JungleSporeGas : SporeGas
    {
        public override string Texture => AssetDirectory.Particles + "MediumSmoke";

        public override bool DoDust => false;
        public float colorShift;

        public override Color EffectColor => Color.Lerp(base.EffectColor, Color.Olive, FablesUtils.PolyInOutEasing(colorShift, 5f));

        public JungleSporeGas(Vector2 position, Vector2 velocity, Vector2 origin, float radius, float scale, float rotationSpeed = 0f, float colorShift = 1f) : base(position, velocity, origin, radius, scale, rotationSpeed)
        {
            this.colorShift = colorShift;
        }
    }
}
