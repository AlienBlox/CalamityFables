namespace CalamityFables.Content.Items.SirNautilusDrops
{
    public class DuatsFavor : ModItem
    {
        public override string Texture => AssetDirectory.SirNautilusDrops + Name;

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            DisplayName.SetDefault("Duat's Favor");
            Tooltip.SetDefault("Unlocks an ability toggle to the left of the inventory\n" +
                "The toggle lets you choose the appearance of gravestones dropped on death\n" +
                "You can also disable graves with the toggle\n" +
                "Biome graves don't count towards the formation of a graveyard");

            //Old tooltip to be restored when more grave type unlocks exist
            /*
            "When enabled, gravestones dropped on death will take on a desertic appearance\n" +
            "Sandstone graves don't count towards the formation of a graveyard");*/
        }

        public override void SetDefaults()
        {
            Item.width = Item.height = 22;
            Item.maxStack = 1;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ItemRarityID.Blue;
            Item.consumable = true;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.UseSound = SoundID.Item4;
            Item.useAnimation = Item.useTime = 30;
        }

        public override bool? UseItem(Player player)
        {
            if (player.itemAnimation > 0 && player.ItemTimeIsZero)
            {
                //unlockedBiomeTorches = true;
                //UsingBiomeTorches = true;
                CustomGravesPlayer mp = player.GetModPlayer<CustomGravesPlayer>();


                mp.Unlock(CustomGravesPlayer.CustomGraveSelectionType.None);
                mp.Unlock(CustomGravesPlayer.CustomGraveSelectionType.Ice);
                mp.Unlock(CustomGravesPlayer.CustomGraveSelectionType.Jungle);
                mp.Unlock(CustomGravesPlayer.CustomGraveSelectionType.Hell);
                mp.Unlock(CustomGravesPlayer.CustomGraveSelectionType.Crimson);
                mp.Unlock(CustomGravesPlayer.CustomGraveSelectionType.Corrupt);
                mp.Unlock(CustomGravesPlayer.CustomGraveSelectionType.Hallow);
                mp.Unlock(CustomGravesPlayer.CustomGraveSelectionType.Sky);
                mp.Unlock(CustomGravesPlayer.CustomGraveSelectionType.Beach);
                mp.Unlock(CustomGravesPlayer.CustomGraveSelectionType.Mushroom);
                //TODO : Mushroom graves unlock item for crabulon

                return mp.Unlock(CustomGravesPlayer.CustomGraveSelectionType.Sandstone);
            }

            return false;
        }
    }
}
