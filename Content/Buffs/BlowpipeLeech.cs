using CalamityFables.Content.Items.EarlyGameMisc;
using CalamityFables.Particles;

namespace CalamityFables.Content.Buffs
{
    public class BlowpipeLeech : ModBuff
    {
        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Neurotoxin");
            Description.SetDefault("Losing life");
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
            BuffID.Sets.CanBeRemovedByNetMessage[Type] = true;
        }

        public override string Texture => AssetDirectory.Buffs + Name;

        public override void Update(NPC NPC, ref int buffIndex)
        {
            NPC.GetGlobalNPC<LeechflifeNPC>().leechlife = true;
            if (Main.rand.NextBool(12))
            {
                Vector2 velocity = Main.rand.NextVector2Circular(1f, 1f);

                float smokeSize = Main.rand.NextFloat(1f, 1.4f);
                Particle smoke = new NeurotoxinMist(NPC.Center + Main.rand.NextVector2Circular(NPC.width / 2, NPC.height / 2), velocity, Color.DodgerBlue * 0.46f, Color.DodgerBlue * 0.6f, Color.DodgerBlue * 0.8f, smokeSize);
                ParticleHandler.SpawnParticle(smoke);
            }
        }
    }
    public class LeechflifeNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public bool leechlife;
        public override void ResetEffects(NPC npc)
        {
            leechlife = false;
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (leechlife)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= ToxicBlowpipe.LIFELEECH_DAMAGEPERSECOND * 2;
            }
        }
    }
}
