using Terraria.DataStructures;
using static CalamityFables.Helpers.FablesUtils;
using CalamityFables.Particles;
using Terraria.Localization;

namespace CalamityFables.Content.Items.EarlyGameMisc
{
    [ReplacingCalamity("PlasmaRod")]
    public class PlasmaRod : ModItem
    {
        public static readonly SoundStyle NoitaZapSound = new("CalamityFables/Sounds/PlasmaRodBlast") { Volume = 0.8f };
        public static readonly SoundStyle WeakShootSound = new("CalamityFables/Sounds/PlasmaRodFire", 3) { Volume = 0.6f, PitchVariance = 0.1f, MaxInstances = 0 };

        public const int MAXBLAST_COST = 60;
        public const float MAXBLAST_DAMAGE_BOOST = 3.5f;
        public const float BLASTREACH = 700f;
        public const float AIMASSISTANGLE = MathHelper.PiOver4;

        public static Asset<Texture2D> MaxxedManaStarOverlay;
        public static Asset<Texture2D> MaxxedManaStarOutline;

        public override string Texture => AssetDirectory.EarlyGameMisc + Name;
        public override void Load()
        {
            FablesNPC.ModifyNPCLootEvent += DropFromGoblins;
            FablesPlayer.OnAchieveFullMana += ShineFullMana;

            if (!Main.dedServ)
            {
                MaxxedManaStarOverlay = ModContent.Request<Texture2D>(AssetDirectory.UI + "MaxMana_Plasma");
                MaxxedManaStarOutline = ModContent.Request<Texture2D>(AssetDirectory.UI + "MaxMana_PlasmaOutline");
            }
        }

        private void ShineFullMana(Player player)
        {
            if (player.HeldItem != null && player.HeldItem.type == Type)
                ParticleHandler.SpawnParticle(new CircularPulseShine(player.Center, new Color(226, 0, 255)));
        }

        private void DropFromGoblins(NPC npc, NPCLoot npcloot)
        {
            if (npc.type == NPCID.GoblinSorcerer)
            {
                npcloot.Add(Type, new Fraction(1, 20));
            }
        }

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            DisplayName.SetDefault("Plasma Rod");
            Tooltip.SetDefault("A powerful staff that waxes and wanes with the user's mana\n"
                             + "Fires huge, searing bolts when you are full on mana, with at least {0} max mana)\n"
                             + "Fires darts of plasma when you don't have full mana\n" +
                             "The plasma darts home in and deal extra damage to enemies marked by the large bolt");
            Item.staff[Item.type] = true;
        }

#if !DEBUG
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MAXBLAST_COST);
#endif

        public override void SetDefaults()
        {
            Item.damage = 10;
            Item.DamageType = DamageClass.Magic;
            Item.width = 42;
            Item.height = 44;
            Item.useTime = 8;
            Item.useAnimation = 8;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 4f;
            Item.mana = 2;
            Item.value = Item.buyPrice(0, 10, 0, 0);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = null;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<PlasmaRodDart>();
            Item.shootSpeed = 13f;
        }

        public override void HoldItem(Player player)
        {
            if (player.whoAmI == Main.myPlayer)
                MaxManaOverlay.SetOverlay(MaxxedManaStarOverlay, MaxxedManaStarOutline, (new Color(226, 0, 255) * 1f) with { A = 0});
        }

        public bool CanBigShoot(Player player) => player.GetFrameStartMana() >= player.statManaMax2 && player.statManaMax2 >= MAXBLAST_COST;

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (CanBigShoot(player))
            {
                mult *= MAXBLAST_COST / (float)Item.mana;
            }
        }

        public override float UseSpeedMultiplier(Player player)
        {
            if (CanBigShoot(player)) //if we cast the big bolt, take longer
                return 0.12f;
            else
                return 1;
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (CanBigShoot(player))   //big chunky noita zap
            {
                type = ModContent.ProjectileType<PlasmaRodBlast>();
                damage = (int)(damage * MAXBLAST_DAMAGE_BOOST);
                velocity *= 0.25f;
            }
            else
            {
                type = ModContent.ProjectileType<PlasmaRodDart>();
                velocity += Main.rand.NextVector2Circular(1.5f, 1.5f);
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (CanBigShoot(player))   //big chunky noita zap
            {
                CameraManager.Quake += 10;
                if (player.velocity.Length() < 8f)
                {
                    player.velocity -= velocity;
                    NetMessage.SendData(MessageID.PlayerControls, -1, -1, null, Main.myPlayer);
                }
                /*
                Vector2 blastVector = velocity;

                NPC bestTarget = Main.npc.OrderByDescending(n => RatePotentialTarget(n, player)).FirstOrDefault();

                if (RatePotentialTarget(bestTarget, player) > 0)
                    blastVector =  bestTarget.Center  - position;
                */
                //Projectile.NewProjectile(source, position, blastVector.SafeNormalize(Vector2.One) * 12f, type, damage, knockback, player.whoAmI);
                Projectile.NewProjectile(source, position, velocity.SafeNormalize(Vector2.One) * 10f, type, damage, knockback, player.whoAmI);
                return false;
            }

            Projectile.NewProjectile(source, position, velocity.SafeNormalize(Vector2.One) * 10f, type, damage, knockback, player.whoAmI, velocity.ToRotation());
            return false;
        }
        /*
        public float RatePotentialTarget(NPC npc, Player player)
        {
            if (!npc.CanBeChasedBy())
                return -1;
            if (!npc.InRangeWithDiagonal(player.Center, BLASTREACH))
                return -1;
            if (Math.Abs((player.Center - npc.Center).AngleBetween(player.Center - Main.MouseWorld)) > AIMASSISTANGLE)
                return -1;
            if (!Collision.CanHitLine(player.Center, 1, 1, npc.position, npc.width, npc.height))
                return -1;

            return Utils.GetLerpValue(BLASTREACH, 0f, npc.Distance(Main.MouseWorld), true);
        }*/

        //item fizz after casting the big bolt (does not work atm)
        public override void UseItemFrame(Player player)
        {
            if (player.itemAnimation < 60)
            {
                if (Main.rand.NextBool(5))
                {
                    int lights = Dust.NewDust(player.itemLocation, 1, 1, 27, 0f, 0f, 150, default(Color), 0.5f); //light
                    Main.dust[lights].noGravity = true;
                    Main.dust[lights].position = Main.dust[lights].position.MoveTowards(player.itemLocation +   //should really crunch this into a function.
                        (Vector2.UnitX.RotatedBy(player.itemRotation) * Main.rand.NextFloat(40, 56) * player.direction) + //approximate length of staff
                        (Vector2.UnitY.RotatedBy(player.itemRotation) * Main.rand.NextFloat(-6, 6)), 100); //approximate width of ball
                }
                int sparks = Dust.NewDust(player.itemLocation, 1, 1, 205, 0f, 0f, 175);
                Main.dust[sparks].noGravity = true;
                //Main.dust[sparks].velocity = Vector2.UnitY * Main.rand.NextFloat(-2.5f);
                Main.dust[sparks].scale = Main.rand.NextFloat(0.5f + (player.itemAnimation / 30f));
                Main.dust[sparks].position = Main.dust[sparks].position.MoveTowards(player.itemLocation +
                    (Vector2.UnitX.RotatedBy(player.itemRotation) * Main.rand.NextFloat(40, 56) * player.direction) + //approximate length of staff
                    (Vector2.UnitY.RotatedBy(player.itemRotation) * Main.rand.NextFloat(-6, 6)), 100); //approximate width of ball

            }
        }
    }

    public class PlasmaRodDart : ModProjectile
    {
        public ref float OriginalRotation => ref Projectile.ai[0];
        public NPC Target {
            get {
                if (Projectile.ai[1] < 0 || Projectile.ai[1] > Main.maxNPCs)
                    return null;

                return Main.npc[(int)Projectile.ai[1]];
            }
            set {
                if (value == null)
                    Projectile.ai[1] = -1;
                else
                    Projectile.ai[1] = value.whoAmI;
            }
        }

        public static float MaxDeviationAngle = MathHelper.PiOver2;
        public static float HomingRange = 350;
        public static float HomingAngle = MathHelper.Pi;

        public static int TRAILLENGHT = 70;
        internal PrimitiveTrail TrailDrawer;
        private List<Vector2> cache;
        private float lensFlareScale;

        public override string Texture => AssetDirectory.Particles + "BloomCircle";

        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Plasma Dart");

            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 30;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
        }

        public override void SetDefaults()
        {
            Projectile.width = 3;
            Projectile.height = 3;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.friendly = true;
            Projectile.timeLeft = 50; //due to extraUpdates, this is much shorter; this is only here to add some pep in the step of the projectile
            Projectile.alpha = 255;

            Projectile.penetrate = 1;
            Projectile.ArmorPenetration = 5;

            Projectile.extraUpdates = 1;
            lensFlareScale = 0.3f;
        }

        public override bool? CanDamage()
        {
            if (Projectile.penetrate == -1)
                return false;
            return base.CanDamage();
        }

        public override bool ShouldUpdatePosition() => Projectile.penetrate != -1;

        public NPC FindTarget()
        {
            float bestScore = 0;
            NPC bestTarget = null;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC potentialTarget = Main.npc[i];

                if (!potentialTarget.CanBeChasedBy(null, false))
                    continue;
                if (!potentialTarget.HasBuff(ModContent.BuffType<Buffs.PlasmaRodFried>()))
                    continue;

                float distance = potentialTarget.Distance(Projectile.Center);
                float angle = Projectile.velocity.AngleBetween((potentialTarget.Center - Projectile.Center));

                float extraDistance = potentialTarget.width / 2 + potentialTarget.height / 2;

                if (distance - extraDistance < HomingRange && angle < HomingAngle / 2f)
                {
                    if (!Collision.CanHit(Projectile.Center, 1, 1, potentialTarget.Center, 1, 1) && extraDistance < distance)
                        continue;

                    float attemptedScore = EvaluatePotentialTarget(distance - extraDistance, angle / 2f);
                    if (attemptedScore > bestScore)
                    {
                        bestTarget = potentialTarget;
                        bestScore = attemptedScore;
                    }
                }
            }
            return bestTarget;

        }

        public float EvaluatePotentialTarget(float distance, float angle)
        {
            float score = 1 - distance / HomingRange * 0.5f;

            score += (1 - Math.Abs(angle) / (HomingAngle / 2f)) * 0.5f;

            return score;
        }

        public bool playedSound = false;

        public override void AI()
        {
            float idealLensFlareScale = Utils.GetLerpValue(0f, 7f, Projectile.velocity.Length(), true);
            lensFlareScale = MathHelper.Lerp(lensFlareScale, idealLensFlareScale, 0.2f);

            if (!playedSound)
            {
                playedSound = true;
                SoundEngine.PlaySound(PlasmaRod.WeakShootSound, Projectile.Center);
            }

            //"dying mode"
            if (Projectile.penetrate == -1)
            {
                if (!Main.dedServ)
                {
                    ManageCache();
                    ManageTrail();
                }
                Projectile.velocity *= 0.95f;

                int sparks = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 27, 0f, 0f, 100);
                Main.dust[sparks].noGravity = true;
                Main.dust[sparks].scale = 0.8f;
                Main.dust[sparks].velocity *= 1.2f;

                int trail = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 205, 0f, 0f, 150);    //spark trail
                Main.dust[trail].velocity *= 0.5f;
                Main.dust[trail].scale = 0.5f;
                Main.dust[trail].noGravity = true;
                Main.dust[trail].velocity += Projectile.velocity;
                return;
            }

            if (Projectile.timeLeft == 50)
            {
                Projectile.rotation = OriginalRotation;
                Target = null;
            }
            else
            {
                Target = FindTarget();
            }

            if (Projectile.timeLeft == 46) //"muzzle flash", projectile appears
            {
                Projectile.rotation = Projectile.velocity.ToRotation();

                for (int i = 0; i < 6; i++)
                {
                    int sparks = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 27, 0f, 0f, 150);    //shadowy
                    Main.dust[sparks].velocity *= 5f;
                    Main.dust[sparks].velocity = (Projectile.rotation + (Main.rand.NextFloatDirection() * MathHelper.PiOver2)).ToRotationVector2() * Main.dust[sparks].velocity.Length();
                    Main.dust[sparks].scale = 1f;
                    Main.dust[sparks].noGravity = true;
                }
                for (int i = 0; i < 7; i++)
                {
                    int sparks = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 205, 0f, 0f, 150);    //venomy
                    Main.dust[sparks].velocity *= 1f;
                    Main.dust[sparks].velocity += Projectile.velocity / 2f;
                    Main.dust[sparks].noGravity = true;
                }

            }

            if (Projectile.timeLeft <= 46)  //projectile dust & primtrail, homing on seared enemies
            {
                if (Target != null)
                {
                    float distanceFromTarget = (Target.Center - Projectile.Center).Length();

                    Projectile.rotation = Projectile.rotation.AngleTowards((Target.Center - Projectile.Center).ToRotation(), 0.18f * (float)Math.Pow((1 - distanceFromTarget / HomingRange), 2));
                }

                Projectile.velocity = Projectile.rotation.ToRotationVector2() * Projectile.velocity.Length();   //change heading

                if (!Main.dedServ)
                {
                    ManageCache();
                    ManageTrail();
                }

                int sparks = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 27, 0f, 0f, 100);
                Main.dust[sparks].noGravity = true;
                Main.dust[sparks].scale = 0.8f;
                Main.dust[sparks].velocity *= 1.2f;

                int trail = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 205, 0f, 0f, 150);    //spark trail
                Main.dust[trail].velocity *= 0.5f;
                Main.dust[trail].scale = 0.5f;
                Main.dust[trail].noGravity = true;
                Main.dust[trail].velocity += Projectile.velocity;

            }

            if (Projectile.timeLeft == 1 && Projectile.penetrate > -1)
            {
                GoGhost();
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                int deathSparks = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 27, 0f, 0f, 150);
                Main.dust[deathSparks].scale = 0.6f;

                int deathSparks2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 205, 0f, 0f, 150);
                Main.dust[deathSparks2].velocity *= 0.8f;
                Main.dust[deathSparks2].scale = 1.2f;
                Main.dust[deathSparks2].noGravity = true;
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (target.HasBuff(ModContent.BuffType<Buffs.PlasmaRodFried>()))
                modifiers.FlatBonusDamage += 4;    //do a bit more damage when we hit a fried enemy
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            GoGhost();
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = oldVelocity;
            GoGhost();
            return false;
        }

        public void GoGhost()
        {
            if (Projectile.penetrate == -1)
                return;

            Projectile.timeLeft = 40;
            Projectile.penetrate = -1;
            Projectile.netUpdate = true;
            Projectile.netSpam = 0;
            Projectile.tileCollide = false;
            Projectile.velocity *= 0.1f;

            if (cache == null)
                return;
            while (cache.Count > 3 && cache[0] == cache[1])
            {
                cache.RemoveAt(0);
            }
        }

        public void ManageCache()
        {
            //Initialize the cache
            if (cache == null)
            {
                cache = new List<Vector2>();

                for (int i = 0; i < TRAILLENGHT; i++)
                {
                    cache.Add(Projectile.Center);
                }
            }

            //Add each new position to the trail if moving
            if (Projectile.penetrate > -1)
                cache.Add(Projectile.Center);

            //if dying, make the trail fade off
            else if (cache.Count > 2)
                cache.RemoveAt(0);


            while (cache.Count > TRAILLENGHT)
            {
                cache.RemoveAt(0);
            }
        }

        public void ManageTrail()
        {
            TrailDrawer = TrailDrawer ?? new PrimitiveTrail(30, f =>
            {
                if (Projectile.penetrate > -1)
                    return 6f;

                return 6f * (float)Math.Pow(Projectile.timeLeft / 50f, 0.5f);

            }, factor =>
            {
                //Pow with a degree between 0 and 1 makes it only fade off near the end of the trail. This makes the trail look very long and stringy.
                float trailOpacity = 0.75f * (float)Math.Pow(factor, 0.1f);
                Color trailColor;

                if (factor > 0.5f)
                    trailColor = Color.Lerp(new Color(78, 5, 177), new Color(255, 96, 255), 2f * (factor - 0.5f));
                else
                    trailColor = Color.Lerp(new Color(57, 59, 57), new Color(78, 5, 177), 2f * factor);

                return trailColor * trailOpacity;
            }, new TriangularTip(8f));

            TrailDrawer.SetPositionsSmart(cache, Projectile.Center, RigidPointRetreivalFunction);
            TrailDrawer.NextPosition = Projectile.Center + Projectile.velocity;
        }


        public override bool PreDraw(ref Color lightColor)  //arcane code i lifted from the toxic blowpipe
        {
            //Draw the trail
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            Effect effect = AssetDirectory.PrimShaders.TaperedTextureMap;
            effect.Parameters["time"].SetValue(0f);
            effect.Parameters["fadeDistance"].SetValue(0.3f);
            effect.Parameters["fadePower"].SetValue(1 / 16f);
            effect.Parameters["trailTexture"].SetValue(ModContent.Request<Texture2D>(AssetDirectory.Noise + "BasicTrail").Value);

            TrailDrawer?.Render(effect, -Main.screenPosition);


            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            //Draw the lens flare
            DrawBloomEffects();

            return false;
        }

        public void DrawBloomEffects()
        {
            //only draw this after the actual projectile exits the rod
            if (Projectile.timeLeft > 46)
                return;

            Texture2D lensFlare = ModContent.Request<Texture2D>(AssetDirectory.Particles + "ThinEndedLine").Value;
            Texture2D bloom = TextureAssets.Projectile[Projectile.type].Value;
            Texture2D visible = ModContent.Request<Texture2D>(AssetDirectory.Visible).Value;

            Vector2 bloomPosition = Projectile.Center - Main.screenPosition - Projectile.velocity * 0.4f;
            Color alphaPurple = MulticolorLerp((Main.GlobalTimeWrappedHourly * 0.8f + Projectile.whoAmI * 0.1f) % 1, Color.MediumOrchid, Color.DeepPink, Color.RoyalBlue) with { A = 0 };

            //Draws 2 layers of circular bloom on the tip of the bolt
            Main.EntitySpriteDraw(bloom, bloomPosition, null, alphaPurple * 0.2f, 0, bloom.Size() / 2f, Projectile.scale * 0.45f, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(bloom, bloomPosition, null, alphaPurple * 0.6f, 0, bloom.Size() / 2f, Projectile.scale * 0.15f, SpriteEffects.None, 0);

            //Draws 2 layer of lens flare ontop of the bolt, scaling with velocity
            Vector2 squishy = new Vector2(0.23f, 0.9f) * lensFlareScale;
            Main.EntitySpriteDraw(lensFlare, Projectile.Center - Main.screenPosition, null, alphaPurple * 0.3f, MathHelper.PiOver2, lensFlare.Size() / 2f, squishy * Projectile.scale, SpriteEffects.None, 0);
            Main.EntitySpriteDraw(lensFlare, Projectile.Center - Main.screenPosition, null, alphaPurple * 0.4f, MathHelper.PiOver2, lensFlare.Size() / 2f, squishy * Projectile.scale * 0.5f, SpriteEffects.None, 0);

            //Draws a solid white square pixel to make the end feel more solid
            Main.EntitySpriteDraw(visible, bloomPosition, null, Color.White, Projectile.rotation, visible.Size() / 2f, Projectile.scale * 3f, SpriteEffects.None, 0);
        }
    }

    public class PlasmaRodBlast : ModProjectile
    {
        public ref float OriginalRotation => ref Projectile.ai[0];
        public NPC Target {
            get {
                if (Projectile.ai[1] < 0 || Projectile.ai[1] > Main.maxNPCs)
                    return null;

                return Main.npc[(int)Projectile.ai[1]];
            }
            set {
                if (value == null)
                    Projectile.ai[1] = -1;
                else
                    Projectile.ai[1] = value.whoAmI;
            }
        }

        public static float MaxDeviationAngle = MathHelper.PiOver2;
        public static float HomingRange = 275;
        public static float HomingAngle = MathHelper.Pi;
        public override string Texture => "CalamityFables/Assets/Invisible";

        internal PrimitiveTrail TrailDrawer;
        private List<Vector2> cache;
        private List<Vector2> zappyCache;
        private float whiteFlashTimer;

        public Vector2 DirectionVector => new Vector2(Projectile.ai[0], Projectile.ai[1]);

        public bool IsJustLingering => Projectile.penetrate <= -1;

        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Plasma Blast");
        }

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.friendly = true;
            Projectile.timeLeft = 80;
            Projectile.alpha = 255;

            Projectile.extraUpdates = 14;
            whiteFlashTimer = 10;
        }

        public override bool ShouldUpdatePosition() => Projectile.penetrate != -1;
        public override bool? CanDamage() => Projectile.penetrate != -1 ? null : false;

        public NPC FindTarget()
        {
            float bestScore = 0;
            NPC bestTarget = null;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC potentialTarget = Main.npc[i];

                if (!potentialTarget.CanBeChasedBy(null, false))
                    continue;

                float distance = potentialTarget.Distance(Projectile.Center);
                float angle = Projectile.velocity.AngleBetween((potentialTarget.Center - Projectile.Center));

                float extraDistance = potentialTarget.width / 2 + potentialTarget.height / 2;

                if (distance - extraDistance < HomingRange && angle < HomingAngle / 2f)
                {
                    if (!Collision.CanHit(Projectile.Center, 1, 1, potentialTarget.Center, 1, 1) && extraDistance < distance)
                        continue;

                    float attemptedScore = EvaluatePotentialTarget(distance - extraDistance, angle / 2f);
                    if (attemptedScore > bestScore)
                    {
                        bestTarget = potentialTarget;
                        bestScore = attemptedScore;
                    }
                }
            }
            return bestTarget;

        }

        public float EvaluatePotentialTarget(float distance, float angle)
        {
            float score = 1 - distance / HomingRange * 0.5f;

            score += (1 - Math.Abs(angle) / (HomingAngle / 2f)) * 0.5f;

            return score;
        }

        public bool playedSound;

        public override void AI()
        {
            if (!playedSound)
            {
                SoundEngine.PlaySound(PlasmaRod.NoitaZapSound, Projectile.Center);
                playedSound = true;
            }

            if (Projectile.timeLeft == 80)
            {
                if (OriginalRotation == 0)
                {
                    OriginalRotation = Projectile.velocity.ToRotation();
                    Projectile.rotation = OriginalRotation;
                }
                Target = null;
            }
            else
            {
                Target = FindTarget();
            }

            if (!Main.dedServ && (IsJustLingering || Projectile.timeLeft < 77))
            {
                ManageCache();
                ManageTrail();
            }

            if (IsJustLingering)
                return;

            if (Projectile.timeLeft < 77) //bolt proper. why don't you wiggle?
            {
                if (zappyCache != null)
                {
                    if (Target != null)
                    {
                        float distanceFromTarget = (Target.Center - Projectile.Center).Length();

                        Projectile.rotation = Projectile.rotation.AngleTowards((Target.Center - Projectile.Center).ToRotation(), 0.10f * (float)Math.Pow((1 - distanceFromTarget / HomingRange), 2));
                    }

                    Projectile.velocity = Projectile.rotation.ToRotationVector2() * Projectile.velocity.Length();   //change heading

                    //Make the dust appear inbetween the recenter points
                    int previousPointIndex = zappyCache.Count - Main.rand.Next(1, 4);
                    Vector2 previousPosition = zappyCache[previousPointIndex];
                    Vector2 nextPosition = zappyCache[previousPointIndex - 1];

                    Vector2 position = Vector2.Lerp(previousPosition, nextPosition, Main.rand.NextFloat()) - Projectile.Size / 2;

                    int core = Dust.NewDust(position, Projectile.width, Projectile.height, 205, 0f, 0f, 150);    //bolt core (venomy)
                    Main.dust[core].noGravity = true;
                    //Main.dust[core].velocity = (Projectile.rotation + (Main.rand.NextFloatDirection() * MathHelper.PiOver2)).ToRotationVector2() * Main.dust[core].velocity.Length();
                    Main.dust[core].velocity = previousPosition.DirectionTo(nextPosition) * 4f;
                    Main.dust[core].scale = 1.5f;

                    int sparks = Dust.NewDust(position, Projectile.width, Projectile.height, 27, 0f, 0f, 150);    //bolt "spray"
                    Main.dust[sparks].noGravity = true;
                    Main.dust[sparks].velocity = previousPosition.DirectionTo(nextPosition) * 4f;
                    Main.dust[sparks].scale = 1.25f;
                }
            }

            //if you didnt hit anything, go "ghost" aka linger with no damage
            if (Projectile.timeLeft <= 1)
            {
                GoGhost();
            }
        }


        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            GoGhost();
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = oldVelocity;
            GoGhost();
            return false;
        }

        public void GoGhost()
        {
            if (Main.myPlayer == Projectile.owner)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<PlasmaRodBoltExplosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            
            Projectile.extraUpdates = 0;
            Projectile.timeLeft = 30;
            Projectile.penetrate = -1;
            Projectile.netUpdate = true;
            Projectile.netSpam = 0;
            Projectile.tileCollide = false;

            if (cache != null)
                cache.Add(Projectile.Center + Projectile.velocity * 2f);

            Projectile.velocity = Vector2.Zero;

            if (cache == null)
                return;

            //Remove all duplicates from the end of the trail
            zappyCache = null;
            while (cache.Count > 3 && cache[0] == cache[1])
            {
                cache.RemoveAt(0);
            }
        }


        public override void OnKill(int timeLeft)
        {
            if (Main.myPlayer == Projectile.owner && !IsJustLingering)
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<PlasmaRodBoltExplosion>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
        }

        public void ManageCache()
        {
            //Initialize the cache
            if (cache == null)
            {
                cache = new List<Vector2>();

                for (int i = 0; i < 140; i++)
                {
                    cache.Add(Projectile.Center);
                }
            }

            //Add each new position to the trail (if moving)
            if (!IsJustLingering)
                cache.Add(Projectile.Center);

            while (cache.Count > 140)
            {
                cache.RemoveAt(0);
            }

            //Every 5 frames, the zappy cache gets "reset".
            if (zappyCache == null || Projectile.timeLeft % 5 == 0)
            {
                zappyCache = new List<Vector2>();

                //The zappy cache takes every fourth part of the main position cache, and wiggles them a bit randomly for the lightning look
                for (int i = 0; i < cache.Count; i += 4)
                {
                    float lerper = i / (float)cache.Count;

                    Vector2 point = cache[i];
                    Vector2 nextPoint = i == cache.Count - 1 ? cache[i - 1] : cache[i + 1];
                    Vector2 dir = Vector2.Normalize(nextPoint - point).RotatedBy(Main.rand.NextBool() ? MathHelper.PiOver2 : -MathHelper.PiOver2);

                    //if were at the tip of the trail or the direction points nowhere, add the trail point
                    if (i > cache.Count - 3 || dir == Vector2.Zero || float.IsNaN(dir.X))
                        zappyCache.Add(point);

                    //Add a point thats wiggly. The furthest from the tip, the wiggliest
                    else
                    {
                        float wiggliness = 25 - lerper * 15f;
                        if (IsJustLingering)
                            wiggliness *= (float)Math.Pow(Projectile.timeLeft / 30f, 0.2); //Wiggles less and less as the projectile fades

                        zappyCache.Add(point + (dir * Main.rand.NextFloat(wiggliness)));
                    }
                }
            }

            //If we are not on a fifth frame, we add a random offset to all the zap trail points, and then also make them move AWAY (lerp negative) from their original position
            else
            {
                for (int i = 0; i < zappyCache.Count; i++)
                {
                    float lerper = i / (float)zappyCache.Count;
                    zappyCache[i] = zappyCache[i] + Main.rand.NextVector2Circular(8f, 8f) * (1 - (float)Math.Pow(lerper, 3f));

                    if (i * 4 < cache.Count)
                        zappyCache[i] = Vector2.Lerp(zappyCache[i], cache[i * 4], -0.1f);
                }
            }
        }

        public void ManageTrail()
        {
            TrailDrawer = TrailDrawer ?? new PrimitiveTrail(40, f =>
            {
                float baseWidth = 50f;
                if (!IsJustLingering)
                    return baseWidth * 0.8f * (float)Math.Pow(f, 0.5f);

                return baseWidth * (float)Math.Pow(f, 0.5f) * (float)Math.Pow(Projectile.timeLeft / 30f, 1.2f);

            },
            factor =>
            {
                float trailOpacity = 0.75f;
                float colorLerper = 1f;
                if (IsJustLingering)
                {
                    colorLerper = Projectile.timeLeft / 30f;
                    trailOpacity *= (float)Math.Pow(Projectile.timeLeft / 30f, 0.1f);
                }

                if (factor > 0.99f)
                    return Color.Transparent;

                Color trailColor;

                Color baseColor = Color.Lerp(new Color(255, 96, 255), Color.White, whiteFlashTimer / 10f);
                Color endColor = Color.Lerp(new Color(78, 5, 177), Color.RoyalBlue, colorLerper);

                trailColor = Color.Lerp(endColor, baseColor, factor);

                return trailColor * trailOpacity;
            });
            if (zappyCache.Count <= 2)
                return;
            TrailDrawer.SetPositionsSmart(zappyCache, Projectile.Center, RigidPointRetreivalFunction);
            TrailDrawer.NextPosition = zappyCache[zappyCache.Count - 2] - zappyCache[zappyCache.Count - 1];
        }


        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.timeLeft > 40 && !IsJustLingering)
                return false;

            if (whiteFlashTimer > 0)
                whiteFlashTimer--;

            //Draw the trail
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            Effect effect = AssetDirectory.PrimShaders.TaperedTextureMap;
            effect.Parameters["time"].SetValue(0f);
            effect.Parameters["fadeDistance"].SetValue(0.3f);
            effect.Parameters["fadePower"].SetValue(1 / 16f);
            effect.Parameters["trailTexture"].SetValue(ModContent.Request<Texture2D>(AssetDirectory.Noise + "BasicTrail").Value);

            TrailDrawer?.Render(effect, -Main.screenPosition);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);


            if (IsJustLingering)
            {
                Texture2D bloom = ModContent.Request<Texture2D>(AssetDirectory.Particles + "Light").Value;

                Vector2 bloomPosition = Projectile.Center - Main.screenPosition - Projectile.velocity * 0.4f;
                if (cache != null)
                    bloomPosition = cache[cache.Count - 3] - Main.screenPosition;

                Color alphaPurple = MulticolorLerp((Main.GlobalTimeWrappedHourly * 0.8f + Projectile.whoAmI * 0.1f) % 1, Color.MediumOrchid, Color.DeepPink, Color.RoyalBlue) with { A = 0 };
                Color alphaWhite = Color.White with { A = 0 };

                float bloomOpacity = (float)Math.Pow(Projectile.timeLeft / 30f, 1.2f);
                float bloomSize = (float)Math.Pow(Projectile.timeLeft / 30f, 0.4f);

                //Draws 2 layers of circular bloom on the tip of the bolt
                Main.EntitySpriteDraw(bloom, bloomPosition, null, alphaPurple * 0.4f * bloomOpacity, 0, bloom.Size() / 2f, bloomSize * Projectile.scale * 1.65f, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(bloom, bloomPosition, null, alphaWhite * bloomOpacity, 0, bloom.Size() / 2f, bloomSize * Projectile.scale * 0.85f, SpriteEffects.None, 0);
                Main.EntitySpriteDraw(bloom, bloomPosition, null, alphaWhite * bloomOpacity, 0, bloom.Size() / 2f, bloomSize * Projectile.scale * 0.55f, SpriteEffects.None, 0);
            }

            return false;
        }

    }

    public class PlasmaRodBoltExplosion : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Plasma Explosion");

            //MESSAGE BUFFER LINE 1542. 
            //HOSTILE PROJECTILES SPAWNED ON THE CLIENT WILL NOT GET SYNCED.
            //THIS IS THE ONLY USE OF THIS SET
            Main.projHostile[Type] = false;
            ProjectileID.Sets.PlayerHurtDamageIgnoresDifficultyScaling[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 64;
            Projectile.height = 64;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.friendly = true;
            Projectile.hostile = true;
            Projectile.timeLeft = 10;
            Projectile.alpha = 255;
            Projectile.tileCollide = false;

            Projectile.penetrate = -1;
        }
        public override string Texture => "CalamityFables/Assets/Invisible";
        public ref float timer => ref Projectile.ai[0];
        public override void AI()
        {
            if (timer == 0)
            {
                for (int i = 0; i < 40; i++)
                {
                    int body = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 134, 0f, 0f, 150, new Color(255, 100, 0));    //lingering sparks
                    Main.dust[body].scale = 1f;
                    Main.dust[body].velocity *= Main.rand.NextFloat(4f, 7f);
                }
                for (int i = 0; i < 20; i++)
                {
                    int sparks = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 27, 0f, 0f, 150);    //shadowflame sparks
                    Main.dust[sparks].position = Projectile.Center;
                    Main.dust[sparks].velocity = Vector2.Normalize(Main.dust[sparks].velocity);
                    Main.dust[sparks].velocity *= Main.rand.NextFloat(5f, 10f);
                    Main.dust[sparks].scale *= 1.1f;
                    Main.dust[sparks].noGravity = true;

                    int goldsparks = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 205, 0f, 0f, 150);    //purple sparks
                    Main.dust[goldsparks].velocity = Vector2.Normalize(Main.dust[goldsparks].velocity);
                    Main.dust[goldsparks].velocity *= Main.rand.NextFloat(5f);
                    Main.dust[goldsparks].position = Projectile.Center;
                    Main.dust[goldsparks].scale = 1.2f;
                    Main.dust[goldsparks].noGravity = true;
                }
            }
            timer++;
        }
        public override bool? CanHitNPC(NPC target) => !target.friendly ? null : false;
        public override bool CanHitPlayer(Player target) => (Projectile.Center.Distance(target.Center) < Projectile.width / 2) ? true : false;
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            modifiers.SourceDamage /= 4;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!target.townNPC)
            {
                target.AddBuff(ModContent.BuffType<Buffs.PlasmaRodFried>(), 480);
            }
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (!target.mount.Active || !target.mount.Cart)
                target.velocity = (target.Center - Projectile.Center).SafeNormalize(-Vector2.UnitY) * 7.5f;
        }
    }
}