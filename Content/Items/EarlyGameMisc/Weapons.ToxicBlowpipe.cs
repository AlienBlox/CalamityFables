using CalamityFables.Particles;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using static CalamityFables.Content.Items.EarlyGameMisc.ImbuedDartGlobalProjectile;
using static CalamityFables.Helpers.FablesUtils;

namespace CalamityFables.Content.Items.EarlyGameMisc
{
    public class ToxicBlowpipe : ModItem
    {
        public static readonly SoundStyle NeurotoxinFireSound = new("CalamityFables/Sounds/ToxicBlowpipeFire") { PitchVariance = 0.2f, MaxInstances = 0, Volume = 0.6f };
        public static readonly SoundStyle AcidFireSound = new("CalamityFables/Sounds/ToxicBlowpipeFireAlt") { PitchVariance = 0.2f, MaxInstances = 0, Volume = 0.6f };

        public static readonly SoundStyle ExplosionSound = new("CalamityFables/Sounds/BlowpipeExplosion") { PitchVariance = 0.1f, Volume = 0.75f };
        public static readonly SoundStyle BubbleSound = new("CalamityFables/Sounds/BlowpipeBubbles") { PitchVariance = 0.1f, Volume = 1.5f };

        public const int LIFELEECH_DAMAGEPERSECOND = 10;

        public override void Load()
        {
            On_WorldGen.KillTile_ShouldDropSeeds += DropSeedsWithBlowpipe;
            FablesWorld.ModifyChestContentsEvent += SpawnInJungleChests;
            FablesItem.ModifyItemLootEvent += DropFromJungleCrates;
        }

        private bool IsSecondaryJungleChestLoot(int itemType) => itemType == ItemID.LivingMahoganyWand || itemType == ItemID.LivingMahoganyLeafWand || itemType == ItemID.BeeMinecart || itemType == ItemID.HoneyDispenser;
        private bool SpawnInJungleChests(Chest chest, Tile chestTile, bool alreadyAddedItem)
        {
            //Jungle chest
            if (chestTile.TileFrameX != 360 || chest.y < Main.maxTilesY / 2 || chestTile.TileType != TileID.Containers)
                return false;

            //1 / 4
            if (!Main.rand.NextBool(4))
                return false;

            int slot = 1;
            while (IsSecondaryJungleChestLoot(chest.item[slot].type) && slot < 20)
                slot++;
            if (slot == 20)
                return false;

            Item item = new Item(Type);
            item.Prefix(ItemLoader.ChoosePrefix(item, Main.rand));
            chest.item[slot] = item;
            return true;
        }

        private void DropFromJungleCrates(Item item, ItemLoot itemLoot)
        {
            if (item.type != ItemID.JungleFishingCrate && item.type != ItemID.JungleFishingCrateHard)
                return;

            List<IItemDropRule> dropRules = itemLoot.Get();
            //Crates have 3 rules
            //1st one is for the crate-specific loot
            //2nd one is for an extra potion, shared between all crates
            //3rd one is for extra bait, shared between all crates

            //The first droprule of the crate-specific rule is the one for the chest items you can get in the crate
            if (dropRules[0] is not AlwaysAtleastOneSuccessDropRule crateSpecificLoot)
                return;

            //First one here has all the "chest" items from the crate
            if (crateSpecificLoot.rules[0] is not SequentialRulesNotScalingWithLuckRule chestItemLoot)
                return;

            //First one is the rarer flower boots drop, second one is the rest of the ivy chest items
            if (chestItemLoot.rules[1] is not OneFromOptionsNotScaledWithLuckDropRule regularItemLootPool)
                return;

            //Add yourself to the end 
            regularItemLootPool.dropIds = regularItemLootPool.dropIds.Append(Type).ToArray();
        }

        private bool DropSeedsWithBlowpipe(On_WorldGen.orig_KillTile_ShouldDropSeeds orig, int x, int y)
        {
            if (orig(x, y))
                return true;

            //Worldgen.GetPlayerForTile is private so lol lmao
            return Main.rand.NextBool() && Main.player[Player.FindClosest(new Vector2(x, y) * 16f, 16, 16)].HasItem(Type);
        }

        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Toxic Blowpipe");
            Tooltip.SetDefault("Left-click to coat your Darts with defense-reducing acid\n"
                + "Right-click to coat your Darts with life-draining neurotoxin\n"
                + "The chemicals are particularly volatile when combined..."); //"The chemicals may take on regenerative or destructive qualities when combined in different ways..."
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;
        }

        internal static Asset<Texture2D> RealSprite;
        public override string Texture => AssetDirectory.EarlyGameMisc + Name + "_Held";

        public override void SetDefaults()
        {
            Item.damage = 16;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 34;
            Item.height = 28;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3;
            Item.value = Item.buyPrice(0, 1, 0, 0);
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = AcidFireSound;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 28f;
            Item.useAmmo = AmmoID.Dart;
            Item.holdStyle = 16; //Custom hold style

            Item.ChangePlayerDirectionOnShoot = false;
        }

        public override void HoldItem(Player player)
        {
            player.SyncMousePosition();
            player.SyncRightClick();
        }

        public override void UseAnimation(Player player)
        {
            Item.UseSound = AcidFireSound;
            if (player.altFunctionUse == 2)
                Item.UseSound = NeurotoxinFireSound;
        }


        public override bool AltFunctionUse(Player player) => true;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile proj = Projectile.NewProjectileDirect(source, position + velocity.SafeNormalize(Vector2.Zero) * 7f, velocity, type, damage, knockback, player.whoAmI);

            InbueType usedInbue = player.altFunctionUse == 2 ? InbueType.Leech : InbueType.Acid;
            proj.GetGlobalProjectile<ImbuedDartGlobalProjectile>().inbue = usedInbue;

            if (Main.netMode == NetmodeID.MultiplayerClient)
                new DartInbuePacket(proj, usedInbue).Send(-1, -1, false);

            return false;
        }

        #region drawcode

        public void SetItemInHand(Player player, Rectangle heldItemFrame)
        {
            //Make the player face where they're aiming.
            if (player.MouseWorld().X > player.Center.X)
            {
                player.ChangeDir(1);
            }
            else
            {
                player.ChangeDir(-1);
            }

            //Default
            Vector2 itemPosition = player.MountedCenter + new Vector2(6f * player.direction, -2f * player.gravDir);
            float itemRotation = (player.MouseWorld() - itemPosition).ToRotation();

            Vector2 itemSize = new Vector2(48, 24);
            Vector2 itemOrigin = new Vector2(-22, 4);
            CleanHoldStyle(player, itemRotation, itemPosition, itemSize, itemOrigin, true);
        }

        public void SetPlayerArms(Player player)
        {
            Vector2 itemPosition = player.MountedCenter + new Vector2(6f * player.direction, -2f * player.gravDir);
            Vector2 handGrabPosition = itemPosition + (player.MouseWorld() - itemPosition).SafeNormalize(Vector2.One) * 10f;

            Vector2 direction = (player.MountedCenter - Vector2.UnitY * 3).DirectionTo(handGrabPosition);
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, direction.ToRotation() - MathHelper.PiOver2);
            player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, direction.ToRotation() - MathHelper.PiOver2);
        }

        public override void HoldStyle(Player player, Rectangle heldItemFrame) => SetItemInHand(player, heldItemFrame);
        public override void UseStyle(Player player, Rectangle heldItemFrame) => SetItemInHand(player, heldItemFrame);
        public override void HoldItemFrame(Player player) => SetPlayerArms(player);
        public override void UseItemFrame(Player player) => SetPlayerArms(player);

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            if (RealSprite == null)
                RealSprite = ModContent.Request<Texture2D>(AssetDirectory.EarlyGameMisc + Name);

            Texture2D properSprite = RealSprite.Value;

            spriteBatch.DrawNewInventorySprite(properSprite, new Vector2(52f, 16f), position, drawColor, origin, scale, new Vector2(0, 0));

            return false;
        }

        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            if (RealSprite == null)
                RealSprite = ModContent.Request<Texture2D>(AssetDirectory.EarlyGameMisc + Name);

            Texture2D properSprite = RealSprite.Value;

            spriteBatch.Draw(properSprite, Item.Center - Main.screenPosition, null, lightColor, rotation, properSprite.Size() / 2f, scale, 0, 0);

            return false;
        }
        #endregion

        public override void AddRecipes()
        {
            //Recipe similar to old Amazon. Jungle weapon, but really easy to get w/ a jungle suicide trip
            CreateRecipe().
                AddIngredient(ItemID.Blowpipe).
                AddIngredient(ItemID.Stinger, 2).
                AddIngredient(ItemID.JungleSpores, 6).
                AddTile(TileID.Anvils).
                Register();
        }
    }

    [Serializable]
    public class DartInbuePacket : Module
    {
        byte whoAmI;
        int identity;
        InbueType inbue;

        public DartInbuePacket(Projectile proj, InbueType inbue)
        {
            whoAmI = (byte)proj.owner;
            identity = proj.identity;
            this.inbue = inbue;
        }

        protected override void Receive()
        {
            Projectile proj = null;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (Main.projectile[i].owner == whoAmI && Main.projectile[i].identity == identity)
                {
                    proj = Main.projectile[i];
                    break;
                }
            }

            if (proj == null || !proj.TryGetGlobalProjectile<ImbuedDartGlobalProjectile>(out var inbuedProj))
                return;

            inbuedProj.inbue = inbue;
            if (Main.netMode == NetmodeID.Server)
                Send(-1, whoAmI, false);
        }
    }

    public class ImbuedDartGlobalProjectile : GlobalProjectile
    {
        public enum InbueType
        {
            None,
            Acid,
            Leech
        }

        public InbueType inbue;
        internal PrimitiveTrail TrailDrawer;
        internal List<Vector2> cache;

        public Color TrailColor => inbue == InbueType.Acid ? Color.OliveDrab : Color.MediumTurquoise;

        public override bool InstancePerEntity => true;
        public override GlobalProjectile Clone(Projectile from, Projectile to)
        {
            return base.Clone(from, to);
        }

        public override bool PreAI(Projectile projectile)
        {
            if (inbue == InbueType.None)
                return true;

            ManageCache(projectile);
            ManageTrail(projectile);

            DoParticleEffects(projectile);

            return true;
        }

        public void DoParticleEffects(Projectile projectile)
        {
            //Little glowy dust
            if (inbue == InbueType.Leech)
            {
                if (Main.rand.NextBool(3))
                {
                    int sparks = Dust.NewDust(projectile.position, projectile.width, projectile.height, 156, 0f, 0f, 100);
                    Main.dust[sparks].noGravity = true;
                    Main.dust[sparks].scale = 0.8f;
                    Main.dust[sparks].velocity = -projectile.velocity * 0.2f + -Vector2.UnitY * Main.rand.NextFloat(1f, 3f);
                }
            }

            //Dripping acid
            if (inbue == InbueType.Acid)
            {
                if (Main.rand.NextBool(3))
                {
                    int sparks = Dust.NewDust(projectile.position, projectile.width, projectile.height, 256, 0f, 0f, 0, Color.GreenYellow);
                    Main.dust[sparks].noGravity = false;
                    Main.dust[sparks].scale = Main.rand.NextFloat(0.5f, 1.2f);
                    Main.dust[sparks].velocity *= 0.2f;
                    Main.dust[sparks].velocity += Main.rand.NextVector2Circular(0.2f, 0.2f);

                    sparks = Dust.NewDust(projectile.position, projectile.width, projectile.height, 163, 0f, 0f, 200);
                    Main.dust[sparks].noGravity = true;
                    Main.dust[sparks].scale = Main.rand.NextFloat(0.5f, 1.2f);
                    Main.dust[sparks].velocity += Main.rand.NextVector2Circular(5f, 4f);
                }
            }
        }

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            //Prevents double dipping damage from the explosion 
            if (inbue == InbueType.Leech && target.HasBuff(ModContent.BuffType<Buffs.BlowpipeAcid>()))
            {
                modifiers.DisableCrit();
                modifiers.ModifyHitInfo += (ref NPC.HitInfo info) =>
                {
                    info.Damage = 1;
                    info.SourceDamage = 1;
                    info.HideCombatText = true;
                };
            }
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (inbue == InbueType.None)
                return;

            if (inbue == InbueType.Acid)
            {
                if (target.HasBuff(ModContent.BuffType<Buffs.BlowpipeLeech>()))
                {
                    target.RequestBuffRemoval(ModContent.BuffType<Buffs.BlowpipeLeech>());

                    Projectile.NewProjectileDirect(projectile.GetSource_FromThis(), projectile.Center, Vector2.Zero, ModContent.ProjectileType<LeechExplosion>(), projectile.damage, 0, projectile.owner);
                    SoundEngine.PlaySound(ToxicBlowpipe.BubbleSound, projectile.position);

                    int smokeCount = Main.rand.Next(15, 38);
                    int mistSparks = Main.rand.Next(45, 68);
                    int sparklyCount = Main.rand.Next(15, 32);

                    for (int i = 0; i < smokeCount; i++)
                    {
                        Vector2 velocity = Main.rand.NextVector2CircularEdge(2f, 2f) * Main.rand.NextFloat(1f, 1.6f);
                        velocity *= Main.rand.NextFloat();
                        float smokeSize = Main.rand.NextFloat(2.5f, 3.3f);
                        Vector2 smokeCenter = projectile.Center + Main.rand.NextVector2Circular(170f, 90f);

                        Particle smoke = new RefreshingMist(smokeCenter, velocity, Color.DodgerBlue * 0.46f, Color.DodgerBlue * 0.6f, Color.DodgerBlue * 0.8f, smokeSize);
                        ParticleHandler.SpawnParticle(smoke);
                    }

                    for (int i = 0; i < mistSparks; i++)
                    {
                        Dust sparks = Dust.NewDustPerfect(projectile.Center + Main.rand.NextVector2Circular(170f, 170f), ModContent.DustType<BlowpipeHealingMistDust>(), Main.rand.NextVector2CircularEdge(10f, 10f));
                        sparks.velocity = Main.rand.NextVector2Circular(1f, 1f);
                        sparks.noGravity = true;
                        sparks.customData = Color.DodgerBlue;
                        sparks.scale = Main.rand.NextFloat(1.5f, 2.75f);
                        sparks.color = Color.Lerp(Color.White, Main.rand.NextBool() ? Color.GreenYellow : Color.SpringGreen, Main.rand.NextFloat());
                        sparks.alpha = Main.rand.Next(110);
                    }

                    for (int i = 0; i < sparklyCount; i++)
                    {
                        Vector2 dustPosition = projectile.position + Main.rand.NextVector2Circular(160, 160);
                        for (int k = 0; k < 3; k++)
                        {
                            Dust sparks = Dust.NewDustPerfect(dustPosition, 156, Main.rand.NextVector2CircularEdge(10f, 10f), 100);
                            sparks.velocity = Main.rand.NextVector2Circular(3f, 3f);
                            sparks.noGravity = true;
                            sparks.scale = 0.8f;
                        }
                    }
                }

                else
                    target.AddBuff(ModContent.BuffType<Buffs.BlowpipeAcid>(), 180);
            }


            else if (inbue == InbueType.Leech)
            {
                if (target.HasBuff(ModContent.BuffType<Buffs.BlowpipeAcid>()))
                {
                    target.RemoveBuff(ModContent.BuffType<Buffs.BlowpipeAcid>());

                    Projectile.NewProjectileDirect(projectile.GetSource_FromThis(), projectile.Center, Vector2.Zero, ModContent.ProjectileType<AcidExplosion>(), (int)(projectile.damage * 1.5f), 0, projectile.owner);
                    CameraManager.Quake += 5;
                }
                else
                    target.AddBuff(ModContent.BuffType<Buffs.BlowpipeLeech>(), 180);
            }
        }

        public void ManageCache(Projectile projectile)
        {
            //Initialize the cache
            if (cache == null)
            {
                cache = new List<Vector2>();

                for (int i = 0; i < 15; i++)
                {
                    cache.Add(projectile.Center + projectile.velocity);
                }
            }

            cache.Add(projectile.Center + projectile.velocity);
            while (cache.Count > 15)
            {
                cache.RemoveAt(0);
            }
        }

        public void ManageTrail(Projectile projectile)
        {
            TrailDrawer = TrailDrawer ?? new PrimitiveTrail(30, WidthFunction, ColorFunction);

            TrailDrawer.SetPositionsSmart(cache, projectile.Center + projectile.velocity, RigidPointRetreivalFunction);
            TrailDrawer.NextPosition = projectile.position + projectile.velocity;
        }

        internal float WidthFunction(float completionRatio)
        {
            return 2f + 3f * (float)Math.Pow(completionRatio, 0.3f);
        }

        internal Color ColorFunction(float completionRatio)
        {
            return TrailColor * 0.8f * (float)Math.Pow(completionRatio, 1.2f);
        }

        public override bool PreDrawExtras(Projectile projectile)
        {
            if (inbue == InbueType.None)
                return true;

            Texture2D bloom = AssetDirectory.CommonTextures.BloomCircle.Value;

            Vector2 bloomPosition = projectile.Center - projectile.velocity.SafeNormalize(Vector2.Zero) * 4f - Main.screenPosition;
            Vector2 scale = new Vector2(0.6f, 1.2f);

            Color inbueColor = inbue == InbueType.Leech ? Color.Aqua : new Color(120, 202, 12);
            inbueColor.A = 0;

            //Draws 2 layers of circular bloom behind the projectile
            Main.EntitySpriteDraw(bloom, bloomPosition, null, inbueColor * 0.4f, projectile.rotation, bloom.Size() / 2f, scale * projectile.scale * 0.3f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(bloom, bloomPosition, null, Color.White with { A = 0 } * 0.5f, projectile.rotation, bloom.Size() / 2f, scale * projectile.scale * 0.12f, SpriteEffects.None, 0);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

            Effect effect = AssetDirectory.PrimShaders.GlowingCoreWithOverlaidNoise;
            effect.Parameters["scroll"].SetValue(-Main.GlobalTimeWrappedHourly * 0.7f * 2.5f);
            effect.Parameters["overlayScroll"].SetValue(-Main.GlobalTimeWrappedHourly * 0.7f);

            effect.Parameters["repeats"].SetValue(2f);
            effect.Parameters["overlayRepeats"].SetValue(2f * 0.2f);
            effect.Parameters["coreShrink"].SetValue(0.5f);
            effect.Parameters["coreOpacity"].SetValue(0.5f);
            effect.Parameters["overlayVerticalScale"].SetValue(0.5f);
            effect.Parameters["overlayMaxOpacityOverlap"].SetValue(2f);

            effect.Parameters["sampleTexture"].SetValue(ModContent.Request<Texture2D>(AssetDirectory.Noise + "BasicTrail").Value);
            effect.Parameters["overlayNoise"].SetValue(ModContent.Request<Texture2D>(AssetDirectory.Noise + "FireTrail").Value);
            TrailDrawer?.Render(effect, -Main.screenPosition);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            return base.PreDrawExtras(projectile);
        }
    }

    public class AcidExplosion : ModProjectile
    {
        //heavily based off the skullbuster skull from SLR.
        public override string Texture => AssetDirectory.EarlyGameMisc + "ToxicSkull";

        private int skullStyle = 1;

        //private float Progress => 1 - (Projectile.timeLeft / 5f);

        //private float Radius => 100 * fadeIn;

        public ref float fadeIn => ref Projectile.ai[1];

        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Acid Explosion");
        }

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 50;
            skullStyle = Main.rand.Next(1, 4);
            Projectile.rotation = Main.rand.NextFloat(-0.2f, 0.2f);
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 50;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (Projectile.timeLeft > 50)
                return false;

            if (AABBvCircle(targetHitbox, Projectile.Center, 90f))
                return true;
            return false;
        }

        public override void AI()
        {
            if (Projectile.timeLeft > 50)
                return;

            if (Projectile.timeLeft == 50)
                BlastEffects();

            Projectile.velocity.Y -= 0.015f;
            if (fadeIn < 1)
                fadeIn += 0.1f;
            else
            {
                Projectile.friendly = false;
                fadeIn += 0.05f;
            }

            if (fadeIn >= 2)
                Projectile.active = false;
        }

        public void BlastEffects()
        {
            int flareCount = Main.rand.Next(8, 15);
            SoundEngine.PlaySound(ToxicBlowpipe.ExplosionSound, Projectile.Center);

            for (int i = 0; i < 25; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(1f, 1f) * Main.rand.NextFloat(1f, 3.6f);

                Color smokeStart = (Main.rand.NextBool() ? Color.OliveDrab : Color.YellowGreen) * 0.4f;
                Color smokeEnd = Color.Chartreuse * 0.4f;
                Color smokeTrueEnd = Color.OliveDrab * 0.7f;

                float smokeSize = Main.rand.NextFloat(1.3f, 2.6f);

                Vector2 smokeCenter = Projectile.Center + velocity.SafeNormalize(Vector2.One) * Main.rand.NextFloat(30f, 70f);

                Particle smoke = new LingeringExplosionSmoke(smokeCenter, velocity, smokeStart, smokeEnd, smokeTrueEnd, smokeSize);
                ParticleHandler.SpawnParticle(smoke);
            }


            for (int i = 0; i < flareCount; i++)
            {
                Vector2 velocity = -Vector2.UnitY.RotatedByRandom(MathHelper.Pi) * Main.rand.NextFloat(8f, 22f);

                float lightSize = Main.rand.NextFloat(0.2f, 0.5f);

                Particle miniLights = new MiniFlareParticle(Projectile.Center, velocity, Color.YellowGreen, Color.DarkOliveGreen, lightSize, 200 - Main.rand.Next(20), true);
                ParticleHandler.SpawnParticle(miniLights);
            }

            for (int i = 0; i < 15; i++)
            {
                Vector2 dir = Main.rand.NextVector2CircularEdge(1f, 1f);
                Dust sparks = Dust.NewDustPerfect(Projectile.Center + dir * Main.rand.NextFloat(10f, 160f), 163, dir * Main.rand.NextFloat(1f, 4f), 200);
                sparks.noGravity = true;
                sparks.scale = Main.rand.NextFloat(0.5f, 1.2f);
                sparks.velocity = Vector2.UnitY * Main.rand.NextFloat(0.2f, 0.5f);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.HasBuff<Buffs.BlowpipeAcid>())
            {
                target.RequestBuffRemoval(ModContent.BuffType<Buffs.BlowpipeAcid>());
                Projectile proj = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<AcidExplosion>(), (int)(Projectile.damage * 1.2f), 0, Projectile.owner);
                proj.timeLeft += 5;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.timeLeft > 50)
                return false;
            Texture2D tex = ModContent.Request<Texture2D>(Texture + skullStyle.ToString()).Value;

            Rectangle frameGlow;

            frameGlow = tex.Frame();

            float opacity = Math.Min(2 - fadeIn, 1);
            float scale = Math.Clamp(fadeIn, 0, 1) + (0.25f * (1 - opacity));
            Color drawColor = (Color.GreenYellow * opacity) with { A = 0 };

            Main.spriteBatch.Draw(tex, Projectile.Center - Main.screenPosition - Vector2.UnitY * 30f, frameGlow, drawColor, Projectile.rotation, tex.Size() / 2, scale, SpriteEffects.None, 0f);

            return false;
        }
    }

    public class LeechExplosion : ModProjectile
    {
        public override string Texture => AssetDirectory.Invisible;

        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Neurotoxin Explosion");
        }

        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 80;
        }

        public override void AI()
        {
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (player.active)
                {
                    if (AABBvCircle(player.Hitbox, Projectile.Center, 150f + 30f * Projectile.timeLeft / 80f))
                    {
                        player.AddBuff(ModContent.BuffType<Buffs.BlowpipeRegen>(), 180);
                    }
                }
            }
        }

        public override bool? CanDamage() => false;
    }

    public class BlowpipeNeurotoxinDust : ModDust
    {
        public override string Texture => AssetDirectory.Visible;

        public override void OnSpawn(Dust dust)
        {
            dust.scale = Main.rand.NextFloat(0.9f, 1.2f);
            dust.noLight = true;
            dust.noLightEmittence = false;
        }

        public override Color? GetAlpha(Dust dust, Color lightColor)
        {
            return Color.White;
        }

        public override bool Update(Dust dust)
        {
            //update position / rotation
            if (!dust.noGravity)
                dust.velocity.Y += 0.1f;
            else
            {
                dust.velocity.Y -= 0.05f;
                if (dust.velocity.Y < -5f)
                    dust.velocity.Y = -5;

                dust.velocity *= 0.985f;
            }

            dust.position += dust.velocity;
            dust.rotation += dust.velocity.Y + dust.velocity.X;

            if (dust.alpha < 80)
                dust.alpha += 6;
            else
                dust.alpha += 2;


            if (dust.alpha > 150)
            {
                dust.active = false;
            }

            if (dust.customData != null && dust.customData is Color)
                dust.color = Color.Lerp(dust.color, (Color)dust.customData, 0.01f);

            dust.scale *= 0.96f;

            if (!dust.noLightEmittence)
            {
                float strength = dust.scale * 1.4f;
                if (strength > 1f)
                {
                    strength = 1f;
                }
                Lighting.AddLight(dust.position, dust.color.ToVector3() * strength * 0.2f);
            }

            if (dust.active)
                NoitaBloomLayer.bloomedDust.Add(new BloomInfo(Color.DodgerBlue, dust.position, dust.scale, dust.alpha));

            return false;
        }
    }

    public class BlowpipeHealingMistDust : ModDust
    {
        public override string Texture => AssetDirectory.Dust + "HealthCross";

        public override void OnSpawn(Dust dust)
        {
            dust.noLight = true;
            dust.noLightEmittence = false;
            dust.rotation = 0;
        }

        public override Color? GetAlpha(Dust dust, Color lightColor)
        {
            return Color.White;
        }

        public override bool Update(Dust dust)
        {
            //update position / rotation
            if (!dust.noGravity)
                dust.velocity.Y += 0.1f;
            else
            {
                dust.velocity.Y -= 0.05f;
                if (dust.velocity.Y < -5f)
                    dust.velocity.Y = -5;

                dust.velocity *= 0.985f;
            }

            dust.position += dust.velocity;

            if (dust.alpha < 80)
                dust.alpha += 6;
            else
                dust.alpha += 2;


            if (dust.alpha > 150)
            {
                dust.active = false;
            }

            if (dust.customData != null && dust.customData is Color)
                dust.color = Color.Lerp(dust.color, (Color)dust.customData, 0.01f);

            dust.scale *= 0.96f;

            if (!dust.noLightEmittence)
            {
                float strength = dust.scale * 0.3f;
                if (strength > 1f)
                {
                    strength = 1f;
                }
                Lighting.AddLight(dust.position, dust.color.ToVector3() * strength * 0.2f);
            }

            if (dust.active)
                NoitaBloomLayer.bloomedDust.Add(new BloomInfo(Color.DodgerBlue, dust.position, dust.scale * 0.3f, dust.alpha));

            return false;
        }
    }

}
