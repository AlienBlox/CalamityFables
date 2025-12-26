using CalamityFables.Particles;

namespace CalamityFables.Content.Buffs
{
    public class BlowpipeAcid : ModBuff
    {
        public override void Load()
        {
            FablesNPC.ModifyIncomingHitEvent += ReduceDefense;
        }

        private void ReduceDefense(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (npc.HasBuff(Type))
                modifiers.Defense.Flat -= 2;
        }

        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Acid");
            Description.SetDefault("Defense reduced by 2");
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
            BuffID.Sets.CanBeRemovedByNetMessage[Type] = true;
        }

        public override string Texture => AssetDirectory.Buffs + Name;

        public override void Update(NPC NPC, ref int buffIndex)
        {
            if (Main.rand.NextBool(4))
            {
                int drip = Dust.NewDust(NPC.position, NPC.width, NPC.height, 256, 0f, 0f, 0, Color.GreenYellow);
                Main.dust[drip].noGravity = false;
                Main.dust[drip].scale = Main.rand.NextFloat(0.5f, 1.2f);
                Main.dust[drip].velocity *= 0.2f;
                Main.dust[drip].velocity += Main.rand.NextVector2Circular(0.2f, 0.2f);
            }

            if (Main.rand.NextBool(8))
            {
                int sparks = Dust.NewDust(NPC.position, NPC.width, NPC.height, 163, 0f, 0f, 200);
                Main.dust[sparks].noGravity = true;
                Main.dust[sparks].scale = Main.rand.NextFloat(0.5f, 1.2f);
                Main.dust[sparks].velocity = Vector2.UnitY * Main.rand.NextFloat(0.2f, 0.5f);
            }


            if (Main.rand.NextBool(7))
            {
                Vector2 velocity = -Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * Main.rand.NextFloat(2f);

                Color smokeStart = Main.rand.NextBool() ? Color.YellowGreen : Color.GreenYellow;
                Color smokeEnd = Color.DarkGreen;

                float smokeSize = Main.rand.NextFloat(0.4f, 0.6f);
                Particle smoke = new MediumMistParticle(NPC.Center + Main.rand.NextVector2Circular(NPC.width / 2, NPC.height / 2), velocity, smokeStart, smokeEnd, smokeSize, 200 - Main.rand.Next(30));
                ParticleHandler.SpawnParticle(smoke);
            }
        }
    }
}
