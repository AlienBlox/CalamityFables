namespace CalamityFables.Content.Buffs
{
    public class PlasmaRodFried : ModBuff
    {
        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Fried");
            Description.SetDefault("Magnetized by a powerful plasma shock");
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
        }

        public override string Texture => AssetDirectory.Buffs + Name;

        public override void Update(NPC NPC, ref int buffIndex)
        {
            if (Main.rand.NextBool(5))
            {
                int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, 134, 0f, 0f, 255, default(Color), 0.6f); //sparkies
                Main.dust[d].velocity = Vector2.UnitY * Main.rand.NextFloat(-2.5f);
                Main.dust[d].noGravity = true;
                int s = Dust.NewDust(NPC.position, NPC.width, NPC.height, 27, 0f, 0f, 150, default(Color), 0.5f); //light
                Main.dust[s].noGravity = true;
            }
        }
    }
}
