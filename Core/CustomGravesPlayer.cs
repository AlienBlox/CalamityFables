using CalamityFables.Content.Boss.MushroomCrabBoss;
using CalamityFables.Content.Tiles.Graves;
using MonoMod.Cil;
using NetEasy;
using System.Reflection;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader.IO;
using static CalamityFables.Helpers.FablesUtils;
using static Mono.Cecil.Cil.OpCodes;
using static Terraria.ModLoader.ModContent;
using MonoMod.RuntimeDetour;

namespace CalamityFables.Core
{
    public partial class CustomGravesPlayer : ModPlayer
    {
        public enum CustomGraveSelectionType
        {
            Regular,
            None,
            Sandstone,
            Ice,
            Jungle,
            Hell,
            Corrupt,
            Crimson,
            Hallow,
            Sky,
            Beach,
            Mushroom,
            Adaptive,
            Random
        }

        public const int GRAVE_TYPE_COUNT = 14;

        public CustomGraveSelectionType graveMode;
        public readonly Dictionary<CustomGraveSelectionType, CustomGraveData> graveData = new Dictionary<CustomGraveSelectionType, CustomGraveData>();
        public CustomGraveData SelectedGrave { 
            get {
                if (graveData.TryGetValue(graveMode, out CustomGraveData selectedData))
                    return selectedData;

                //Failsafe
                InitializeData();
                if (graveData.TryGetValue(graveMode, out selectedData))
                    return selectedData;
                return null;
            }
        }

        public static List<BuilderToggle> BuilderToggles;
        public static int DummyToggleType;
        private static readonly MethodInfo DrawAccTogglesMethod = typeof(Main).GetMethod("DrawBuilderAccToggles_Inner", BindingFlags.NonPublic | BindingFlags.Instance);
        public static ILHook DrawAccTogglesHook;

        public override void Load()
        {
            On_Player.DropTombstone += DropCustomTombstones;

            if (DrawAccTogglesMethod != null)
                DrawAccTogglesHook = new ILHook(DrawAccTogglesMethod, AddGraveSelectionToUI);


            var builderToggleField = typeof(BuilderToggleLoader).GetField("BuilderToggles", BindingFlags.Static | BindingFlags.NonPublic);
            if (builderToggleField != null)
                BuilderToggles = (List<BuilderToggle>)builderToggleField.GetValue(null);
        }
        public override void Unload()
        {
            DrawAccTogglesHook?.Undo();
        }

        #region Detours and IL
        private void AddGraveSelectionToUI(ILContext il)
        {
            ILCursor cursor = new ILCursor(il);
            int builderToggleIndex = 10;
            int toggleType = 16;
            int positionIndex = 0;

            int endIndexIndex = 8;
            int startIndexIndex = 7;
            int iteratorIndex = 9;


            //Gets the iterator and end index variables so we can navigate to the loop's end
            if (!cursor.TryGotoNext(MoveType.After,
                    i => i.MatchLdloca(out endIndexIndex),
                    i => i.MatchCall<Main>("BuilderTogglePageHandler"),
                    i => i.MatchLdloc(out startIndexIndex),
                    i => i.MatchStloc(out iteratorIndex)))
            {
                LogILEpicFail("Add gravestone toggle to UI", "Could not locate call for BuilderTogglePageHandler");
                return;
            }

            //Gets the position calculation
            if (!cursor.TryGotoNext(MoveType.After,
                    i => i.MatchLdloc(iteratorIndex),
                    i => i.MatchLdcI4(12),
                    i => i.MatchRem(),
                    i => i.MatchLdcI4(24),
                    i => i.MatchMul(),
                    i => i.MatchConvR4(),
                    i => i.MatchNewobj<Vector2>(),
                    i => i.MatchCall<Vector2>("op_Addition"),
                    i => i.MatchStloc(out positionIndex)))
            {
                LogILEpicFail("Add gravestone toggle to UI", "Could not locate position calculation");
                return;
            }

            if (!cursor.TryGotoNext(MoveType.After,
                    i => i.MatchLdloc(out builderToggleIndex),
                    i => i.MatchCallvirt<BuilderToggle>("get_Type"),
                    i => i.MatchStloc(out toggleType)))
            {
                LogILEpicFail("Add gravestone toggle to UI", "Could not locate property call for builderToggle.Type");
                return;
            }

            ILLabel skipLoopLabel = cursor.DefineLabel();
            cursor.Emit(Ldloc, toggleType);
            cursor.Emit(Ldloc, positionIndex);
            cursor.EmitDelegate(DrawTombstoneStyleIcon);
            cursor.Emit(Brtrue, skipLoopLabel);

            //Get the label that loops
            if (!cursor.TryGotoNext(MoveType.Before,
                    i => i.MatchLdloc(iteratorIndex),
                    i => i.MatchLdcI4(1),
                    i => i.MatchAdd(),
                    i => i.MatchStloc(iteratorIndex),

                    i => i.MatchLdloc(iteratorIndex),
                    i => i.MatchLdloc(endIndexIndex),
                    i => i.MatchBlt(out ILLabel _)))
            {
                LogILEpicFail("Add gravestone toggle to UI", "Could not locate loop end");
                return;
            }
            cursor.MarkLabel(skipLoopLabel);
        }

        #endregion

        #region Properties about unlock states
        public bool UnlockedAnyGraveOption {
            get {
                foreach (CustomGraveData data in graveData.Values)
                    if (data.Unlocked && data.graveType != CustomGraveSelectionType.Regular)
                        return true;
                return false;
            }
        }
        public bool UnlockedAnyBiomeGraveOption {
            get {
                foreach (CustomGraveData data in graveData.Values)
                    if (data.biomePickPriority != -1 && data.Unlocked)
                        return true;
                return false;
            }
        }

        public CustomGraveSelectionType NextValidGraveType(int direction = 1)
        {
            if (!UnlockedAnyGraveOption)
                return CustomGraveSelectionType.Regular;

            CustomGraveSelectionType currentGraveType = (CustomGraveSelectionType)(((int)graveMode + direction).ModulusPositive(GRAVE_TYPE_COUNT));
            while (true)
            {
                if (graveData[currentGraveType].Unlocked)
                    return currentGraveType;
                currentGraveType = (CustomGraveSelectionType)(((int)currentGraveType + direction).ModulusPositive(GRAVE_TYPE_COUNT));
            }
        }
        #endregion

        public void InitializeData()
        {
            graveData.Clear();

            graveData.Add(CustomGraveSelectionType.Regular, new CustomGraveData(CustomGraveSelectionType.Regular, "Default", this, () => true));
            graveData.Add(CustomGraveSelectionType.None, new CustomGraveData(CustomGraveSelectionType.None, "Disabled", this));
            graveData.Add(CustomGraveSelectionType.Sandstone, new CustomGraveData(CustomGraveSelectionType.Sandstone, "Desert", this,
                SandstoneGrave.ProjectileTypes, GoldenSandstoneGrave.ProjectileTypes, p => p.ZoneDesert || p.ZoneUndergroundDesert || p.ZoneBeach, 1f));
            graveData.Add(CustomGraveSelectionType.Ice, new CustomGraveData(CustomGraveSelectionType.Ice, "Snow", this,
                FrozenGrave.ProjectileTypes, GoldenFrozenGrave.ProjectileTypes, p => p.ZoneSnow, 1f));
            graveData.Add(CustomGraveSelectionType.Jungle, new CustomGraveData(CustomGraveSelectionType.Jungle, "Jungle", this,
                JungleGrave.ProjectileTypes, LihzahrdGrave.ProjectileTypes, p => p.ZoneJungle || p.ZoneLihzhardTemple, 1.1f));
            graveData.Add(CustomGraveSelectionType.Hell, new CustomGraveData(CustomGraveSelectionType.Hell, "Hell", this,
                AshenGrave.ProjectileTypes, MantleGrave.ProjectileTypes, p => p.ZoneUnderworldHeight, 3f));
            graveData.Add(CustomGraveSelectionType.Corrupt, new CustomGraveData(CustomGraveSelectionType.Corrupt, "Corruption", this,
                CorruptGrave.ProjectileTypes, DemoniteGrave.ProjectileTypes, p => p.ZoneCorrupt, 2.5f));
            graveData.Add(CustomGraveSelectionType.Crimson, new CustomGraveData(CustomGraveSelectionType.Crimson, "Crimson", this,
                CrimsonGrave.ProjectileTypes, CrimtaneGrave.ProjectileTypes, p => p.ZoneCrimson, 2.5f));
            graveData.Add(CustomGraveSelectionType.Hallow, new CustomGraveData(CustomGraveSelectionType.Hallow, "Hallow", this,
                PearlstoneGrave.ProjectileTypes, CrystalGrave.ProjectileTypes, p => p.ZoneHallow, 2.5f));
            graveData.Add(CustomGraveSelectionType.Sky, new CustomGraveData(CustomGraveSelectionType.Sky, "Sky", this,
                SkyGrave.ProjectileTypes, SkywareGrave.ProjectileTypes, p => p.ZoneSkyHeight, 2f));
            graveData.Add(CustomGraveSelectionType.Beach, new CustomGraveData(CustomGraveSelectionType.Beach, "Beach", this,
                SandyGrave.ProjectileTypes, CoralGrave.ProjectileTypes, p => p.ZoneBeach, 1.5f));
            graveData.Add(CustomGraveSelectionType.Mushroom, new CustomGraveData(CustomGraveSelectionType.Mushroom, "GlowingMushroom", this,
                MyceliumGrave.ProjectileTypes, GoldenMyceliumGrave.ProjectileTypes, p => p.ZoneGlowshroom, 2.7f));
            graveData.Add(CustomGraveSelectionType.Adaptive, new CustomGraveData(CustomGraveSelectionType.Adaptive, "BiomeMatching", this, () => UnlockedAnyBiomeGraveOption));
            graveData.Add(CustomGraveSelectionType.Random, new CustomGraveData(CustomGraveSelectionType.Random, "Random", this, () => UnlockedAnyBiomeGraveOption));
        }

        public bool Unlock(CustomGraveSelectionType type)
        {
            if (graveData[type].Unlocked)
                return false;
            if (graveData[type].unlockOverride != null)
                return false;

            graveData[type].Unlocked = true;
            graveMode = type;
            return true;
        }

        #region Overriding tombstones
        private void DropCustomTombstones(On_Player.orig_DropTombstone orig, Player self, long coinsOwned, NetworkText deathText, int hitDirection)
        {
            bool rich = coinsOwned > 100000;
            CustomGravesPlayer modPlayer = self.GetModPlayer<CustomGravesPlayer>();

            if (modPlayer.graveMode == CustomGraveSelectionType.None)
                return;

            //Crabulon dot takes precedence and spawns mycelial tombstones, unless the player specifically is using no graves
            if (self.HasBuff<CrabulonDOT>())
            {
                SpawnTombstone(self, rich, MyceliumGrave.ProjectileTypes, GoldenMyceliumGrave.ProjectileTypes, deathText, hitDirection);
                return;
            }

            if (modPlayer.graveMode == CustomGraveSelectionType.Regular)
                orig(self, coinsOwned, deathText, hitDirection);

            else if (modPlayer.graveMode == CustomGraveSelectionType.Adaptive)
            {
                float highestPickPriority = -1;
                CustomGraveData highestPickData = null;
                foreach (CustomGraveData data in modPlayer.graveData.Values)
                {
                    if (data.biomePickPriority > highestPickPriority && data.Unlocked && data.isPlayerInMatchingBiome(self))
                    {
                        highestPickPriority = data.biomePickPriority;
                        highestPickData = data;
                    }
                }

                if (highestPickData == null)
                    orig(self, coinsOwned, deathText, hitDirection);
                else
                    SpawnTombstone(self, rich, highestPickData.gravesPool, highestPickData.richGravesPool, deathText, hitDirection);
            }

            else if (modPlayer.graveMode == CustomGraveSelectionType.Random)
            {
                List<int> unlockedGravePool = new List<int>() { ProjectileID.Tombstone, ProjectileID.GraveMarker, ProjectileID.Gravestone, ProjectileID.CrossGraveMarker, ProjectileID.Obelisk };
                List<int> unlockedRichGravePool = new List<int>() { ProjectileID.RichGravestone1, ProjectileID.RichGravestone2, ProjectileID.RichGravestone3, ProjectileID.RichGravestone4, ProjectileID.RichGravestone5 };

                foreach (CustomGraveData data in modPlayer.graveData.Values)
                {
                    if (data.biomePickPriority > -1 && data.Unlocked)
                    {
                        unlockedGravePool.AddRange(data.gravesPool);
                        unlockedRichGravePool.AddRange(data.richGravesPool);
                    }
                }

                SpawnTombstone(self, rich, unlockedRichGravePool, unlockedRichGravePool, deathText, hitDirection);
            }

            else if (modPlayer.SelectedGrave.gravesPool != null)
                SpawnTombstone(self, rich, modPlayer.SelectedGrave.gravesPool, modPlayer.SelectedGrave.richGravesPool, deathText, hitDirection);

        }

        private void SpawnTombstone(Player player, bool rich, List<int> poorGravesPool, List<int> richGravesPool, NetworkText deathText, int hitDirection)
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                float graveHorizontalSpeed = Math.Min(Main.rand.NextFloat(3.5f), 2f);
                if (Main.rand.NextBool())
                    graveHorizontalSpeed *= -1;

                int graveType = Main.rand.Next(poorGravesPool);
                if (rich)
                    graveType = Main.rand.Next(richGravesPool);

                //Copied from the base method
                IEntitySource source = player.GetSource_Misc("PlayerDeath_TombStone");
                Vector2 graveVelocity = new Vector2(Main.rand.NextFloat(1f, 3f) * hitDirection + graveHorizontalSpeed, Main.rand.NextFloat(-4f, -2f));
                int projectileSpawned = Projectile.NewProjectile(source, player.Center, graveVelocity, graveType, 0, 0f, Main.myPlayer);

                //Set the graves text
                DateTime now = DateTime.Now;
                string str = now.ToString("D");
                if (GameCulture.FromCultureName(GameCulture.CultureName.English).IsActive)
                    str = now.ToString("MMMM d, yyy");
                string miscText = deathText.ToString() + "\n" + str;
                Main.projectile[projectileSpawned].miscText = miscText;
            }
        }
        #endregion

        #region drawing
        public static Asset<Texture2D> TombstoneIcons;
        private bool DrawTombstoneStyleIcon(int toggleType, Vector2 position)
        {
            if (toggleType != DummyToggleType)
                return false;

            CustomGravesPlayer modPlayer = Main.LocalPlayer.GetModPlayer<CustomGravesPlayer>();

            if (TombstoneIcons == null)
                TombstoneIcons = Request<Texture2D>(AssetDirectory.UI + "GravestoneSelection");
            Texture2D tex = TombstoneIcons.Value;
            Rectangle frame = tex.BetterFrame(GRAVE_TYPE_COUNT, 2, (int)modPlayer.graveMode);
            float iconScale = 0.9f;

            //Position is centered fsr
            position -= frame.Size() / 2f;
            position += Vector2.One * 2;

            bool hovered = false;
            if (Main.mouseX > position.X && (float)Main.mouseX < (float)position.X + (float)frame.Width * iconScale && Main.mouseY > position.Y && (float)Main.mouseY < (float)position.Y + (float)frame.Height * iconScale)
            {
                hovered = true;
                Main.LocalPlayer.mouseInterface = true;

                //Hover text
                Main.instance.MouseText(modPlayer.SelectedGrave.name, 0, 0);
                Main.mouseText = true;

                //On click, flip between modes
                if (Main.mouseLeft && Main.mouseLeftRelease)
                {
                    SoundEngine.PlaySound(SoundID.MenuTick);
                    modPlayer.graveMode = modPlayer.NextValidGraveType();
                    modPlayer.SyncSelectedGrave();
                }

                //On right click, go back
                else if (Main.mouseRight && Main.mouseRightRelease)
                {
                    SoundEngine.PlaySound(SoundID.MenuTick);
                    modPlayer.graveMode = modPlayer.NextValidGraveType(-1);
                    modPlayer.SyncSelectedGrave();
                }
            }

            //Draw the icons
            Main.spriteBatch.Draw(tex, position, frame, Color.White, 0f, Vector2.Zero, iconScale, SpriteEffects.None, 0f);
            if (hovered)
                Main.spriteBatch.Draw(tex, position, tex.BetterFrame(GRAVE_TYPE_COUNT, 2, (int)modPlayer.graveMode, 1), Main.OurFavoriteColor, 0f, Vector2.Zero, iconScale, SpriteEffects.None, 0f);

            //Fuck gamepad i think. Nique ta mère
            //UILinkPointNavigator.SetPosition(6000 + gamepadPointOffset, vector + rectangle.Size() * 0.65f);
            return true;
        }
        #endregion

        #region Syncing and loading
        public override void OnEnterWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                NetEasy.Module packet = new SyncAllOfMyGravesPacket(this);
                packet.Send(-1, -1, false);
            }
        }

        public void SyncSelectedGrave()
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
                return;
            SyncSelectedGravesPacket packet = new SyncSelectedGravesPacket(this);
            packet.Send(-1, Player.whoAmI, false);
        }

        public override void SaveData(TagCompound tag)
        {
            tag["selectedGrave"] = (int)graveMode;
            foreach (CustomGraveData data in graveData.Values)
            {
                if (data.unlockOverride == null)
                    tag["unlocked" + data.graveType.ToString() + "Grave"] = data.Unlocked;
            }
        }

        public override void LoadData(TagCompound tag)
        {
            InitializeData();

            graveMode = (CustomGraveSelectionType)tag.GetInt("selectedGrave");
            foreach (CustomGraveData data in graveData.Values)
            {
                if (data.unlockOverride == null)
                    data.Unlocked = tag.GetBool("unlocked" + data.graveType.ToString() + "Grave");
            }
        }
        #endregion

        public class CustomGraveData
        {
            public readonly CustomGraveSelectionType graveType;
            public readonly LocalizedText label;
            public string name => label.Value;
            public readonly Func<Player, bool> isPlayerInMatchingBiome = null;
            public readonly Func<bool> unlockOverride = null;
            public readonly float biomePickPriority = -1;
            public readonly CustomGravesPlayer player;

            public readonly List<int> gravesPool;
            public readonly List<int> richGravesPool;

            internal bool _unlocked;
            public bool Unlocked {
                get {
                    if (unlockOverride != null)
                        return unlockOverride();
                    return _unlocked;
                }
                set {
                    _unlocked = value;
                    if (Main.netMode != NetmodeID.MultiplayerClient)
                        return;
                    SyncUnlockedGravesPacket packet = new SyncUnlockedGravesPacket(player, graveType, value);
                    packet.Send(-1, player.Player.whoAmI, false);
                }
            }

            public CustomGraveData(CustomGraveSelectionType graveType, string name, CustomGravesPlayer player, Func<bool> unlockOverride = null)
            {
                this.graveType = graveType;
                this.label = CalamityFables.Instance.GetLocalization("Extras.BiomeGravestones." + name);
                this.player = player;
                this.unlockOverride = unlockOverride;
            }

            public CustomGraveData(CustomGraveSelectionType graveType, string name, CustomGravesPlayer player, List<int> graves, List<int> richGraves, Func<Player, bool> inBiome, float biomePriority)
            {
                this.graveType = graveType;
                this.label = CalamityFables.Instance.GetLocalization("Extras.BiomeGravestones." + name);
                this.player = player;

                gravesPool = graves;
                richGravesPool = richGraves;

                isPlayerInMatchingBiome = inBiome;
                biomePickPriority = biomePriority;
            }
        }
    }

    public class DummyGraveToggle : BuilderToggle
    {
        public override bool Active() => Main.LocalPlayer.GetModPlayer<CustomGravesPlayer>().UnlockedAnyGraveOption;
        public override string DisplayValue() => "";
        public override string Texture => AssetDirectory.Invisible;

        protected override void Register()
        {
            base.Register();

            if (CustomGravesPlayer.BuilderToggles == null)
                return;

            //Remove itself from the end of the list, and insert itself earlier
            CustomGravesPlayer.BuilderToggles.RemoveAt(Type);
            CustomGravesPlayer.BuilderToggles.Insert(2, this);
            CustomGravesPlayer.DummyToggleType = Type;
        }


        //Remove our thing before tml auto removes modded ones, because it only remvoes from the end of the list
        public override void Unload()
        {
            if (CustomGravesPlayer.BuilderToggles != null)
                CustomGravesPlayer.BuilderToggles.RemoveAt(2);
        }

    }

    [Serializable]
    public class SyncUnlockedGravesPacket : NetEasy.Module
    {
        public readonly byte whoAmI;
        public byte graveType;
        public bool unlockState;

        public SyncUnlockedGravesPacket(CustomGravesPlayer player, CustomGravesPlayer.CustomGraveSelectionType type, bool unlockState)
        {
            whoAmI = (byte)player.Player.whoAmI;
            graveType = (byte)type;
            this.unlockState = unlockState;
        }

        protected override void Receive()
        {
            CustomGravesPlayer mp = Main.player[whoAmI].GetModPlayer<CustomGravesPlayer>();
            if (!mp.graveData.ContainsKey((CustomGravesPlayer.CustomGraveSelectionType)graveType))
                mp.InitializeData();
            mp.graveData[(CustomGravesPlayer.CustomGraveSelectionType)graveType]._unlocked = unlockState;
        }
    }

    [Serializable]
    public class SyncSelectedGravesPacket : NetEasy.Module
    {
        public readonly byte whoAmI;
        public int graveType;

        public SyncSelectedGravesPacket(CustomGravesPlayer player)
        {
            whoAmI = (byte)player.Player.whoAmI;
            graveType = (int)player.graveMode;
        }

        protected override void Receive()
        {
            CustomGravesPlayer mp = Main.player[whoAmI].GetModPlayer<CustomGravesPlayer>();
            mp.graveMode = (CustomGravesPlayer.CustomGraveSelectionType)graveType;
        }
    }

    [Serializable]
    public class SyncAllOfMyGravesPacket : NetEasy.Module
    {
        public readonly byte whoAmI;
        public bool[] unlockStates;
        public int selectedGrave;

        public SyncAllOfMyGravesPacket(CustomGravesPlayer player)
        {
            whoAmI = (byte)player.Player.whoAmI;
            unlockStates = new bool[player.graveData.Count];

            selectedGrave = (int)player.graveMode;

            int i = 0;
            foreach (CustomGravesPlayer.CustomGraveData data in player.graveData.Values)
            {
                if (data.unlockOverride == null)
                {
                    unlockStates[i] = data.Unlocked;
                    i++;
                }
            }
        }

        protected override void Receive()
        {
            CustomGravesPlayer mp = Main.player[whoAmI].GetModPlayer<CustomGravesPlayer>();
            mp.InitializeData();

            CalamityFables.Instance.Logger.Debug("Loading unlock states from player graves");
            CalamityFables.Instance.Logger.Debug(unlockStates.ToString());

            mp.graveMode = (CustomGravesPlayer.CustomGraveSelectionType)selectedGrave;

            int i = 0;
            foreach (CustomGravesPlayer.CustomGraveData data in mp.graveData.Values)
            {
                if (data.unlockOverride == null && unlockStates.Length < i )
                {
                    data.Unlocked = unlockStates[i];
                    i++;
                }
            }
        }
    }
}
