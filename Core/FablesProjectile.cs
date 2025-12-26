namespace CalamityFables.Core
{
    public partial class FablesProjectile : GlobalProjectile
    {
        public override void Load()
        {
            On_Main.CacheProjDraws += ResetDrawOrderCaches;
            FablesDrawLayers.DrawThingsBehindSolidTilesEvent += DrawCachedProjectilesBehindTiles;
        }

        public static List<int> DrawBehindTilesAlways = new List<int>();
        private void ResetDrawOrderCaches(On_Main.orig_CacheProjDraws orig, Main self)
        {
            DrawBehindTilesAlways.Clear();
            orig(self);
        }

        //Copy of main drawcachednpcs but its private so rip
        private void DrawCachedProjectilesBehindTiles()
        {
            if (DrawBehindTilesAlways.Count == 0)
                return;

            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);

            Main.CurrentDrawnEntity = null;
            Main.CurrentDrawnEntityShader = 0;

            for (int i = 0; i < DrawBehindTilesAlways.Count; i++)
            {
                try
                {
                    Main.instance.DrawProj(DrawBehindTilesAlways[i]);
                }
                catch (Exception e)
                {
                    TimeLogger.DrawException(e);
                    Main.projectile[DrawBehindTilesAlways[i]].active = false;
                }
            }

            Main.CurrentDrawnEntity = null;
            Main.CurrentDrawnEntityShader = 0;
            Main.spriteBatch.End();
        }

        private void DrawCachedProjectiles() => throw new NotImplementedException();

        public override bool InstancePerEntity => true;

        public int supercritHits;

        public delegate void ModifyHitNPCDelegate(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers);
        public static event ModifyHitNPCDelegate ModifyHitNPCEvent;
        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (supercritHits > 0 && projectile.CritChance > 100)
                modifiers.CritDamage += (projectile.CritChance - 100) / 100f;

            ModifyHitNPCEvent?.Invoke(projectile, target, ref modifiers);
        }

        public delegate void OnHitNPCDelegate(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone);
        public static event OnHitNPCDelegate OnHitNPCEvent;
        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            supercritHits--;
            OnHitNPCEvent?.Invoke(projectile, target, hit, damageDone);
        }

        public delegate bool? CanUseGrappleDelegate(int type, Player player);
        public static event CanUseGrappleDelegate CanUseGrappleEvent;
        public override bool? CanUseGrapple(int type, Player player)
        {
            if (CanUseGrappleEvent == null)
                return null;

            bool forceYes = false;
            foreach (CanUseGrappleDelegate check in CanUseGrappleEvent.GetInvocationList())
            {
                bool? result = check(type, player);
                if (result.HasValue && result.Value == false)
                    return false;
                if (result.HasValue && result.Value)
                    forceYes = true;
            }

            if (forceYes)
                return true;
            return null;
        }

        public delegate void ProjectileAction(Projectile projectile);
        public static event ProjectileAction AIEvent;

        public override void AI(Projectile projectile)
        {
            AIEvent?.Invoke(projectile);

            //WE HAVE TO DO THAT BECAUSE FERTILIZER FSR ONLY CALLS GROWTREEFROMSAPLING FOR NON MODDED SAPLINGS
            if (projectile.type == ProjectileID.Fertilizer && Main.netMode != NetmodeID.MultiplayerClient)
            {
                int checkXStart =  Math.Max(2, (int)(projectile.position.X / 16f) - 1);
                int checkXEnd = Math.Min((int)((projectile.position.X + (float)projectile.width) / 16f) + 2, Main.maxTilesX - 2);
                int checkYStart = Math.Max(2, (int)(projectile.position.Y / 16f) - 1);
                int checkYEnd = Math.Min((int)((projectile.position.Y + (float)projectile.height) / 16f) + 2, Main.maxTilesY - 2) ;


                for (int i = checkXStart; i < checkXEnd; i++)
                {
                    for (int j = checkYStart; j < checkYEnd; j++)
                    {
                        if (!(projectile.position.X + projectile.width > i * 16) || !(projectile.position.X < (i + 1) * 16) || !(projectile.position.Y + projectile.height > j * 16) || !(projectile.position.Y < (j + 1) * 16) || !Main.tile[i, j].HasTile)
                            continue;
;
                        Tile tile = Main.tile[i, j];
                        if (tile.TileType >= TileID.Count && TileID.Sets.CommonSapling[tile.TileType])
                        {
                            bool underground = j > (int)Main.worldSurface - 1;
                            if (Main.remixWorld && j >= (int)Main.worldSurface - 1 && j < Main.maxTilesY - 20)
                                underground = false;

                            FablesGeneralSystemHooks.GrowModdedSaplingDelegate growEvent = FablesGeneralSystemHooks.FertilizeSaplingEvent.GetInvocation(Main.tile[i, j].TileType);
                            if (growEvent != null)
                                growEvent(i, j, underground, true);
                        }
                    }
                }
            }
        }
    }
}
