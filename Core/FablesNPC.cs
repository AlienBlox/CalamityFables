using Terraria.DataStructures;

namespace CalamityFables.Core
{
    public partial class FablesNPC : GlobalNPC
    {
        public override void Load()
        {
            On_Main.DrawNPCHeadBoss += ModifyBossMapIconDrawing;
            On_NPC.GetTileCollisionParameters += ModifyCollisionParameters;
            On_NPC.ApplyTileCollision += CustomCollisionApplication;
            On_NPC.Collision_MoveSlopesAndStairFall += DisableSlopesAndStairs;
            On_NPC.ScaleStats_UseStrengthMultiplier += PreventStrenghtMult;
            On_Main.CacheNPCDraws += ResetDrawOrderCaches;
            FablesDrawLayers.DrawThingsBehindSolidTilesEvent += DrawNPCsAlwaysBehindTiles;
        }

        private void PreventStrenghtMult(On_NPC.orig_ScaleStats_UseStrengthMultiplier orig, NPC self, float strength)
        {
            if (!FablesSets.NoJourneyStengthScaling[self.type])
                orig(self, strength);
        }

        public static List<int> DrawBehindTilesAlways = new List<int>();
        private void ResetDrawOrderCaches(On_Main.orig_CacheNPCDraws orig, Main self)
        {
            DrawBehindTilesAlways.Clear();
            orig(self);
        }

        //Copy of main drawcachednpcs but its private so rip
        private void DrawNPCsAlwaysBehindTiles()
        {
            if (DrawBehindTilesAlways.Count == 0)
                return;

            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);

            for (int i = 0; i < DrawBehindTilesAlways.Count; i++)
            {
                try
                {
                    Main.instance.DrawNPC(DrawBehindTilesAlways[i], true);
                }
                catch
                {
                    Main.npc[DrawBehindTilesAlways[i]].active = false;
                }
            }

            Main.spriteBatch.End();
        }


        /// <summary>
        /// Lets you disable stairs and slope collision for this NPC by returning true
        /// </summary>
        public static event DisableSlopesDelegate DisableSlopesEvent;
        public delegate bool DisableSlopesDelegate(NPC npc);

        private void DisableSlopesAndStairs(On_NPC.orig_Collision_MoveSlopesAndStairFall orig, NPC self, bool fall)
        {
            if (DisableSlopesEvent != null)
            {
                foreach (DisableSlopesDelegate del in DisableSlopesEvent.GetInvocationList())
                    if (del(self))
                        return;
            }

            orig(self, fall);
        }


        /// <summary>
        /// Lets you override the way the collision is applied to the NPC <br/>
        /// The only thing necessary to do is to set the NPC's velocity using <see cref="Collision.TileCollision(Vector2, Vector2, int, int, bool, bool, int)"/> or <see cref="Collision.AdvancedTileCollision(bool[], Vector2, Vector2, int, int, bool, bool, int)"/> <br/>
        /// Return true to prevent vanilla collision application from being ran
        /// </summary>
        public static event ApplyCollisionDelegate ApplyCollisionEvent;
        public delegate bool ApplyCollisionDelegate(NPC npc, bool fall, Vector2 collisionPosition, int collisionWidth, int collisionHeight);
     
        private void CustomCollisionApplication(On_NPC.orig_ApplyTileCollision orig, NPC self, bool fall, Vector2 cPosition, int cWidth, int cHeight)
        {
            //Check for any custom collision and return if we found one
            if (ApplyCollisionEvent != null)
            {
                foreach (ApplyCollisionDelegate del in ApplyCollisionEvent.GetInvocationList())
                    if (del(self, fall,cPosition, cWidth, cHeight))
                        return;
            }

            orig(self, fall, cPosition, cWidth, cHeight);
        }

        /// <summary>
        /// Runs before tile collision is applied to the NPC's velocity <br/>
        /// Use this if you want the NPC to have a different tile collision shape than their full hitbox
        /// </summary>
        public static event ModifyCollisionParametersDelegate ModifyCollisionParametersEvent;
        public delegate void ModifyCollisionParametersDelegate(NPC npc, ref Vector2 collisionPosition, ref int collisionWidth, ref int collisionHeight);
        private void ModifyCollisionParameters(On_NPC.orig_GetTileCollisionParameters orig, NPC self, out Vector2 cPosition, out int cWidth, out int cHeight)
        {
            orig(self, out cPosition, out cWidth, out cHeight);
            if (ModifyCollisionParametersEvent != null)
            {
                foreach (ModifyCollisionParametersDelegate del in ModifyCollisionParametersEvent.GetInvocationList())
                    del(self, ref cPosition, ref cWidth, ref cHeight);
            }
        }

        public delegate void ModifyBossMapIconDrawingDelegate(NPC npc, ref byte alpha, ref float headScale, ref float rotation, ref SpriteEffects effects, ref int slotID, ref float x, ref float y);
        public static event ModifyBossMapIconDrawingDelegate ModifyBossMapIconDrawingEvent;
        private void ModifyBossMapIconDrawing(On_Main.orig_DrawNPCHeadBoss orig, Entity theNPC, byte alpha, float headScale, float rotation, SpriteEffects effects, int npcID, float x, float y)
        {
            NPC npc = (NPC)theNPC;
            ModifyBossMapIconDrawingEvent?.Invoke(npc, ref alpha, ref headScale, ref rotation, ref effects, ref npcID, ref x, ref y);
            orig(theNPC, alpha, headScale, rotation, effects, npcID, x, y);
        }

        public delegate void ModifyNPCLootDelegate(NPC npc, NPCLoot npcloot);
        public static event ModifyNPCLootDelegate ModifyNPCLootEvent;
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            ModifyNPCLootEvent?.Invoke(npc, npcLoot);
        }

        public delegate void OnHitByProjectileDelegate(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone);
        public static event OnHitByProjectileDelegate OnHitByProjectileEvent;
        public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            OnHitByProjectileEvent?.Invoke(npc, projectile, hit, damageDone);
        }

        public delegate void ModifyHitByProjectileDelegate(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers);
        public static event ModifyHitByProjectileDelegate ModifyHitByProjectileEvent;
        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            ModifyHitByProjectileEvent?.Invoke(npc, projectile, ref modifiers);
        }

        public delegate void ModifyIncomingHitDelegate(NPC npc, ref NPC.HitModifiers modifiers);
        public static event ModifyIncomingHitDelegate ModifyIncomingHitEvent;
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            ModifyIncomingHitEvent?.Invoke(npc, ref modifiers);
        }


        public delegate void UpdateLifeRegenDelegate(NPC npc, ref int damage);
        public static event UpdateLifeRegenDelegate UpdateLifeRegenEvent;
        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            UpdateLifeRegenEvent?.Invoke(npc, ref damage);
        }

        public delegate void EditSpawnRateDelegate(Player player, ref int spawnRate, ref int maxSpawns);
        public static event EditSpawnRateDelegate EditSpawnRateEvent;
        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            EditSpawnRateEvent.Invoke(player, ref spawnRate, ref maxSpawns);
        }



        public delegate void HitEffectDelegate(NPC npc, NPC.HitInfo hit);
        public static event HitEffectDelegate HitEffectEvent;
        public override void HitEffect(NPC npc, NPC.HitInfo hit)
        {
            HitEffectEvent?.Invoke(npc, hit);
        }


        public delegate void NPCActionDelegate(NPC npc);
        public static event NPCActionDelegate OnKillEvent;
        public override void OnKill(NPC npc)
        {
            OnKillEvent?.Invoke(npc);
        }


        public static event NPCActionDelegate PostAIEvent;
        public override void PostAI(NPC npc)
        {
            PostAIEvent?.Invoke(npc);
        }

        public delegate void SpawnNPCDelegate(int npc, int tileX, int tileY);
        public static event SpawnNPCDelegate SpawnNPCEvent;
        public override void SpawnNPC(int npc, int tileX, int tileY)
        {
            SpawnNPCEvent?.Invoke(npc, tileX, tileY);
        }

        public delegate void ModifyShopDelegate(NPCShop shop);
        public static event ModifyShopDelegate ModifyShopEvent;
        public override void ModifyShop(NPCShop shop)
        {
            ModifyShopEvent?.Invoke(shop);
        }

        public override bool InstancePerEntity => true;
        public override void ResetEffects(NPC npc)
        {
            MiscTags.Clear();
        }

        public Dictionary<string, bool> MiscTags = new Dictionary<string, bool>();
    }
}

namespace CalamityFables.Helpers
{
    public static partial class FablesUtils
    {
        public static void SetNPCFlag(this NPC npc, string flagKey)
        {
            npc.GetGlobalNPC<FablesNPC>().MiscTags[flagKey] = true;
        }

        public static bool GetNPCFlag(this NPC npc, string flagKey)
        {
            if (npc.GetGlobalNPC<FablesNPC>().MiscTags.TryGetValue(flagKey, out bool flag))
                return flag;
            return false;
        }
    }
}
