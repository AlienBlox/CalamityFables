using MonoMod.Cil;
using System.Reflection;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader.Core;
using static Mono.Cecil.Cil.OpCodes;

namespace CalamityFables.Core
{
    public class RenderTargetsManager : ModSystem
    {
        private Vector2 oldScreenSize;
        public static float RTSize = 1f;
        public static bool NoViewMatrixPrims = false;

        public static List<RenderTarget> targets = new();

        public override void OnModLoad()
        {
            foreach (Type type in AssemblyManager.GetLoadableTypes(CalamityFables.Instance.Code))
            {
                if (type.IsSubclassOf(typeof(RenderTarget)) && !type.IsAbstract)
                {
                    targets.Add((RenderTarget)Activator.CreateInstance(type));
                }
            }
        }

        public override void OnModUnload()
        {
            foreach (RenderTarget rt in targets)
                rt.Dispose();
            targets.Clear();
        }

        public override void PostUpdateEverything()
        {
            CheckScreenSize();
        }

        public delegate void ResizeRenderTargetDelegate();
        public static event ResizeRenderTargetDelegate ResizeRenderTargetEvent;
        public void CheckScreenSize()
        {
            if (!Main.dedServ && !Main.gameMenu)
            {
                Vector2 newScreenSize = new Vector2(Main.screenWidth, Main.screenHeight);
                if (oldScreenSize != newScreenSize)
                {
                    ResizeRenderTargetEvent?.Invoke();
                    foreach (RenderTarget rt in targets)
                        rt.InitializeTarget();
                }
                oldScreenSize = newScreenSize;
            }
        }

        public delegate void DrawToRenderTargetsDelegate();
        public static event DrawToRenderTargetsDelegate DrawToRenderTargetsEvent;
        private void DrawToRenderTargets(On_Main.orig_CheckMonoliths orig)
        {
            if (!Main.dedServ && Main.spriteBatch != null && Main.graphics.GraphicsDevice != null && !Main.gameMenu)
            {
                DrawToRenderTargetsEvent?.Invoke();
                foreach (RenderTarget rt in targets)
                {
                    if (!rt.DrawToTarget())
                        rt.framesSinceLastDrawn++;
                }
            }

            orig();
        }

        /// <summary>
        /// Use this to clear your dust caches, before the dusts get updated
        /// Use this instead of looping through every dust before drawing to your RT to save on performance
        /// </summary>
        public static event Action ClearDustCachesEvent;
        public override void PreUpdateDusts() => ClearDustCachesEvent?.Invoke();

        /// <summary>
        /// Use this to sort your dust caches after they have been filled
        /// </summary>
        public static event Action SortDustCachesEvent;
        public override void PostUpdateDusts()
        {
            if (!Main.dedServ)
                SortDustCachesEvent?.Invoke();
        }


        public static bool SwitchToRenderTarget(RenderTarget2D renderTarget)
        {
            GraphicsDevice gD = Main.graphics.GraphicsDevice;

            if (Main.gameMenu || renderTarget is null)
                return false;

            gD.SetRenderTarget(renderTarget);
            gD.Clear(Color.Transparent);
            return true;
        }

        public override void Load()
        {
            On_Main.CheckMonoliths += DrawToRenderTargets;
            IL_TileDrawing.PrepareForAreaDrawing += LogTilePositions;
        }

        private void LogTilePositions(ILContext il)
        {
            ILCursor cursor = new ILCursor(il);
            cursor.EmitDelegate(ResetCachedPositions);

            int tileIndex = 4;
            int iIndex = 2;
            int jIndex = 3;


            if (!cursor.TryGotoNext(MoveType.After,
                i => i.MatchLdarg(3),
                i => i.MatchStloc(out iIndex)
                ))
            {
                FablesUtils.LogILEpicFail("Add tile position caching", "Could not locate setting i");
                return;
            }

            if (!cursor.TryGotoNext(MoveType.After,
                i => i.MatchLdarg(1),
                i => i.MatchLdcI4(2),
                i => i.MatchSub(),
                i => i.MatchStloc(out jIndex)
                ))
            {
                FablesUtils.LogILEpicFail("Add tile position caching", "Could not locate setting j");
                return;
            }

            if (!cursor.TryGotoNext(MoveType.After,
                i => i.MatchLdsflda<Main>("tile"),
                i => i.MatchLdloc(jIndex),
                i => i.MatchLdloc(iIndex),
                i => i.MatchCall<Tilemap>("get_Item"),
                i => i.MatchStloc(out tileIndex)
                ))
            {
                FablesUtils.LogILEpicFail("Add tile position caching", "Could not locate the tile local field");
                return;
            }

            ILLabel skipLazyPreparationLabel = null;

            if (!cursor.TryGotoNext(MoveType.After,
                i => i.MatchLdarg(5),
                i => i.MatchBrtrue(out skipLazyPreparationLabel)
                ))
            {
                FablesUtils.LogILEpicFail("Add tile position caching", "Could not locate the lazyPreparation check");
                return;
            }

            cursor.GotoLabel(skipLazyPreparationLabel);
            cursor.Emit(Ldloc, tileIndex);
            cursor.Emit(Ldloc, jIndex);
            cursor.Emit(Ldloc, iIndex);
            cursor.EmitDelegate(CheckTileForCaching);
        }

        private static void ResetCachedPositions() => ClearCachedTilePositions?.Invoke();
        public static event Action ClearCachedTilePositions;

        public delegate void CheckForTileCachingDelegate(Tile t, int i, int j);
        public static event CheckForTileCachingDelegate AddTileToCacheEvent;

        private static void CheckTileForCaching(Tile tile, int i, int j)
        {
            AddTileToCacheEvent?.Invoke(tile, i, j);
        }

        public override void Unload()
        {
            ResizeRenderTargetEvent = null;
        }
    }
}