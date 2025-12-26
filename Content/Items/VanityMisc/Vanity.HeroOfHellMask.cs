using CalamityFables.Content.NPCs.Sky;
using Terraria.DataStructures;

namespace CalamityFables.Content.Items.VanityMisc
{
    [AutoloadEquip(EquipType.Head)]
    public class HeroOfHellMask : ModItem
    {
        public override string Texture => AssetDirectory.MiscVanity + Name;
        public static int equipSlot;
        public static int equipSlotHurt;

        public override void Load()
        {
            if (Main.dedServ)
                return;

            equipSlotHurt = EquipLoader.AddEquipTexture(Mod, Texture + "_HeadHurt", EquipType.Head, this, "HeroOfHellHurt");
        }

        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Hero of Hell Mask");
            Tooltip.SetDefault("'Save me...'");

            ItemID.Sets.ShimmerTransformToItem[ItemID.AshWoodHelmet] = Type;

            if (Main.dedServ)
                return;
            equipSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;

            // Common values for every boss mask
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 75);
            Item.vanity = true;
            Item.maxStack = 1;
        }

        public override void EquipFrameEffects(Player player, EquipType type)
        {
            if (player.GetModPlayer<FablesPlayer>().JustHurtTimer > 0.5f)
                player.head = equipSlotHurt;
        }
    }

    [AutoloadEquip(EquipType.Body)]
    public class HeroOfHellChestplate: ModItem
    {
        public override string Texture => AssetDirectory.MiscVanity + Name;
        public static int altEquipSlot;

        public override void Load()
        {
            if (Main.dedServ)
                return;

            altEquipSlot = EquipLoader.AddEquipTexture(Mod, Texture + "_Body2", EquipType.Body, this, "HeroOfHellBody2");
        }

        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Hero of Hell Chestplate");
            ItemID.Sets.ShimmerTransformToItem[ItemID.AshWoodBreastplate] = Type;


            if (Main.dedServ)
                return;

            ArmorIDs.Body.Sets.HidesArms[altEquipSlot] = true;
            ArmorIDs.Body.Sets.HidesTopSkin[altEquipSlot] = true;
            int regularEquipSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);

            ArmorIDs.Body.Sets.HidesArms[regularEquipSlot] = true;
            ArmorIDs.Body.Sets.HidesTopSkin[regularEquipSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 75);
            Item.vanity = true;
            Item.maxStack = 1;
        }

        public override void EquipFrameEffects(Player player, EquipType type)
        {
            if (player.miscCounter % 7 >= 4)
                player.body = altEquipSlot;
        }
    }

    [AutoloadEquip(EquipType.Legs)]
    public class HeroOfHellGreaves : ModItem
    {
        public override string Texture => AssetDirectory.MiscVanity + Name;

        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Hero of Hell Greaves");
            ItemID.Sets.ShimmerTransformToItem[ItemID.AshWoodGreaves] = Type;
            if (Main.dedServ)
                return;

            int regularEquipSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Legs);
            ArmorIDs.Legs.Sets.HidesBottomSkin[regularEquipSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 75);
            Item.vanity = true;
            Item.maxStack = 1;
        }
    }
}
