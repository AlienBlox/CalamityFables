using CalamityFables.Particles;

namespace CalamityFables.Content.Buffs
{
    public class BlowpipeRegen : ModBuff
    {
        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Refreshing Mist");
            Description.SetDefault("Quickly regenerating life");
            Main.buffNoSave[Type] = true;
        }

        public override string Texture => AssetDirectory.Buffs + Name;

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<BlowGenPlayer>().regenBuff = true;
            if (Main.rand.NextBool(6))
            {
                Vector2 velocity = Main.rand.NextVector2Circular(1f, 1f);

                float smokeSize = Main.rand.NextFloat(1f, 1.4f);
                Particle smoke = new RefreshingMist(player.Center + Main.rand.NextVector2Circular(player.width / 2, player.height / 2), velocity, Color.DodgerBlue * 0.46f, Color.DodgerBlue * 0.6f, Color.DodgerBlue * 0.8f, smokeSize, dustSpawnRate: 1 / 32f);
                ParticleHandler.SpawnParticle(smoke);
            }

            if (Main.rand.NextBool(10))
            {
                Vector2 dustPosition = player.Center + Main.rand.NextVector2Circular(player.width / 2, player.height / 2);
                for (int k = 0; k < 3; k++)
                {
                    Dust sparks = Dust.NewDustPerfect(dustPosition, 156, Main.rand.NextVector2CircularEdge(10f, 10f), 100);
                    sparks.velocity = Main.rand.NextVector2Circular(3f, 3f);
                    sparks.noGravity = true;
                    sparks.scale = 0.8f;
                }
            }
        }
    }
    public class BlowGenPlayer : ModPlayer
    {
        public bool regenBuff;

        public override void ResetEffects()
        {
            regenBuff = false;
        }

        public override void UpdateLifeRegen()
        {
            if (regenBuff)
                Player.lifeRegen += 7;
        }
    }
}
