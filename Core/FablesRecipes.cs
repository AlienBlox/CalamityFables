using Terraria.Localization;

namespace CalamityFables.Core
{
    public class FablesRecipes : ModSystem
    {
        public static int AnyCopperBarGroup, AnyGoldBarGroup, AnyGoldCrownGroup;

        public override void AddRecipeGroups()
        {
            // Gold and Platinum
            RecipeGroup goldBarGroup = new RecipeGroup(() => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.GoldBar)}", new int[]
            {
                ItemID.GoldBar,
                ItemID.PlatinumBar
            });
            AnyGoldBarGroup = RecipeGroup.RegisterGroup("AnyGoldBar", goldBarGroup);

            // Copper and Tin
            RecipeGroup copperBarGroup = new RecipeGroup(() => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.CopperBar)}", new int[]
            {
                ItemID.CopperBar,
                ItemID.TinBar
            });
            AnyCopperBarGroup = RecipeGroup.RegisterGroup("AnyCopperBar", copperBarGroup);



            RecipeGroup goldCrownGroup = new RecipeGroup(() => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ItemID.GoldCrown)}", new int[]
            {
                ItemID.GoldCrown,
                ItemID.PlatinumCrown
            });
            AnyGoldCrownGroup = RecipeGroup.RegisterGroup("AnyGoldCrown", goldCrownGroup);
        }

    }
}
