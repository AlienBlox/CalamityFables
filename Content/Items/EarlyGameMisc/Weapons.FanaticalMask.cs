using CalamityFables.Packets;
using ReLogic.Utilities;
using static CalamityFables.Helpers.FablesUtils;

namespace CalamityFables.Content.Items.EarlyGameMisc
{
    public class FanaticalMask : ModItem
    {
        public static readonly SoundStyle ScreamSound = new SoundStyle("CalamityFables/Sounds/HorrorScream", 3);
        public static readonly SoundStyle NeckBreakSound = new SoundStyle("CalamityFables/Sounds/NeckBreak");
        public static readonly SoundStyle FullChargeSound = new SoundStyle("CalamityFables/Sounds/FanaticalMaskFullCharge");
        public static readonly SoundStyle FullChargeLoopSound = new SoundStyle("CalamityFables/Sounds/FanaticalMaskFullChargeLoop") { IsLooped = true, PlayOnlyIfFocused = true };

        public override string Texture => AssetDirectory.EarlyGameMisc + Name;


        public override void Load()
        {
            FablesNPC.ModifyNPCLootEvent += DropFromBloodMoons;
        }

        private void DropFromBloodMoons(NPC npc, NPCLoot npcloot)
        {
            if (npc.type == NPCID.BloodZombie || npc.type == NPCID.Drippler)
            {
                npcloot.Add(Type, new Fraction(1, 100));
            }
        }

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            DisplayName.SetDefault("Fanatical Mask");
            Tooltip.SetDefault("Dealing damage charges up energy within the mask\n" +
                "Release once the mask is fully charged to unleash the monster you’ve become\n" +
                "[c/C12E0F:\"If all hope is lost, pray you are killed before they lower their masks\"]");
        }

        public override void SetDefaults()
        {
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 45;
            Item.useTime = 45;
            Item.knockBack = 5.5f;
            Item.width = 32;
            Item.mana = 4;
            Item.height = 32;
            Item.damage = 11;
            Item.noUseGraphic = true;
            Item.shoot = ModContent.ProjectileType<FanaticalMaskProjectile>();
            Item.shootSpeed = 12f;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(gold: 3);
            Item.DamageType = DamageClass.Magic;
            Item.channel = true;
            Item.noMelee = true;
            Item.autoReuse = true;
        }
        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] <= 0;

        public override void HoldItem(Player player)
        {
            player.SyncMousePosition();
        }
    }

    public class FanaticalMaskProjectile : ModProjectile
    {
        public const float BLOODCHARGEPERHIT = 1 / (15f);
        public const float TENDRIL_DAMAGE_MULTIPLIER = 6;

        public override string Texture => AssetDirectory.EarlyGameMisc + "FanaticalMask_Mask";
        public Player Owner => Main.player[Projectile.owner];

        public ref float DeployedFrames => ref Projectile.ai[0];
        public ref float BloodCharge => ref Projectile.ai[1];
        public Vector2 MaskPosition => Owner.Center - Vector2.UnitY * 8f * Owner.gravDir + Vector2.UnitX * 6 * Owner.direction;
        public float PutMaskOnTimer => SineInEasing(1 - Math.Clamp(DeployedFrames / 25f, 0f, 1f), 1);

        public SlotId fullChargeLoopSlot;
        public ref float ShootVolume => ref Projectile.localAI[0];
        public ref float VignetteStrenghtenTimer => ref Projectile.localAI[1];


        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Fanatical Mask");
        }
        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override bool ShouldUpdatePosition() => false;
        public override bool? CanDamage() => false;
        public override bool? CanCutTiles() => false;


        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            // Kill the projectile if the player dies or gets crowd controlled
            if (!player.active || player.dead || player.noItems || player.CCed || !player.channel || (Main.myPlayer == Projectile.owner && Main.mapFullscreen))
            {
                Projectile.Kill();
                return;
            }
            Projectile.timeLeft = 2;

            if (DeployedFrames == 0)
                ShootVolume = 1;

            if (DeployedFrames > 20 && DeployedFrames % 30 > 10 && DeployedFrames % 4 == 0)
            {
                if (Main.npc.Where(n => n.active && !n.friendly && !n.townNPC && n.Distance(Projectile.Center) < 1000 + n.HalfDiagonalLenght()).Count() > 0)
                {
                    bool manaOK = player.CheckMana(player.ActiveItem(), -1, true, false);
                    if (manaOK)
                    {
                        ShootVolume -= 0.04f;
                        if (ShootVolume < 0)
                            ShootVolume = 0;

                        SoundEngine.PlaySound(SoundID.NPCHit19 with { Volume = SoundID.NPCHit19.Volume * ShootVolume }, Projectile.Center);

                        if (Main.myPlayer == Projectile.owner)
                        {
                            int projID = ModContent.ProjectileType<FanaticalMaskGlobule>();

                            Vector2 toMouse = player.DirectionTo(player.MouseWorld());
                            Vector2 spawnPosition = player.MountedCenter - Vector2.UnitY * player.gravDir * 10f - toMouse * 40f + toMouse.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-1f, 0f) * 50f * player.direction;

                            Projectile shot = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), spawnPosition, spawnPosition.DirectionTo(player.MouseWorld()) * 10f, projID, 10, 1, player.whoAmI);
                        }
                    }
                }

                else
                {
                    ShootVolume = 1;
                }
            }


            if (BloodCharge > 1)
                BloodCharge = 1;

            if (player.whoAmI == Main.myPlayer)
            {
                ScreenDesaturation.desaturationOverride = BloodCharge * 0.24f;
                VignetteFadeEffects.vignetteOpacityOverride = BloodCharge * 0.3f + SineOutEasing(VignetteStrenghtenTimer, 1) * 0.3f;

                VignetteStrenghtenTimer *= 0.965f;

                if (BloodCharge >= 1)
                {
                    if (!SoundEngine.TryGetActiveSound(fullChargeLoopSlot, out var loopSound))
                        fullChargeLoopSlot = SoundEngine.PlaySound(FanaticalMask.FullChargeLoopSound);

                    if (fullChargeLoopSlot != SlotId.Invalid)
                        SoundHandler.TrackSound(fullChargeLoopSlot);
                }
            }

            Projectile.Center = MaskPosition;
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.ThreeQuarters, (MathHelper.Pi + MathHelper.PiOver4 * 1.9f + PutMaskOnTimer * MathHelper.PiOver4) * player.direction);
            player.direction = (player.MouseWorld().X - player.Center.X).NonZeroSign();
            player.heldProj = Projectile.whoAmI;
            player.SetDummyItemTime(2);
            if (player.mount.Active)
                player.mount.Dismount(player);
            DeployedFrames++;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            bool left = player.direction * player.gravDir == -1;

            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Texture2D bloomTex = AssetDirectory.CommonTextures.BloomCircle.Value;

            //Convert to int to remove the jitter.
            Vector2 headDrawPosition = new Vector2((int)player.position.X, (int)player.position.Y - player.HeightOffsetVisual) + Vector2.UnitY * player.gfxOffY;

            //This is so bad  i cant make it work with mounts
            /*
            float test3 = player.HeightOffsetVisual; //20 for slimy saddle, //6 for witch broom
            float test = player.mount.PlayerOffset; //20 for slimy saddle, //6 for witch broom
            float test2 = player.mount.YOffset; //11 for slimy saddle, //8 for witch broom
            player.sitting.GetSittingOffsetInfo(player, out Vector2 posOffset, out float seatYOffset);
            */

            //So instead we just calculate a real displacement from the center
            Vector2 displacementFromHead = player.Size / 2;
            displacementFromHead += new Vector2(player.direction * 6, -8 * player.gravDir).RotatedBy(PutMaskOnTimer * MathHelper.PiOver2 * player.direction * player.gravDir);

            //Rotate the displacement based on the players rotation
            Vector2 differenceFromRotationOrigin = displacementFromHead - player.fullRotationOrigin;
            displacementFromHead = player.fullRotationOrigin + differenceFromRotationOrigin.RotatedBy(player.fullRotation);
            headDrawPosition += displacementFromHead;

            Color bloomColor = Color.Red * (float)Math.Pow(BloodCharge, 2f);
            bloomColor.A = 0;

            float maskRotaçion = player.fullRotation + PutMaskOnTimer * MathHelper.PiOver4 * player.direction * player.gravDir;
            if (player.gravDir == -1)
                maskRotaçion += MathHelper.Pi;

            Main.EntitySpriteDraw(bloomTex, headDrawPosition - Vector2.UnitX * player.direction * 3 - Main.screenPosition, null, bloomColor, 0, bloomTex.Size() / 2f, 0.24f, 0, 1);
            Main.EntitySpriteDraw(tex, headDrawPosition - Main.screenPosition, null, lightColor, maskRotaçion, tex.Size() / 2f, 1f, left ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);

            return false;
        }

        public override void OnKill(int timeLeft)
        {
            if (BloodCharge >= 1)
            {
                SoundEngine.PlaySound(FanaticalMask.ScreamSound, Projectile.Center);

                if (Math.Abs(Vector2.Dot(Vector2.UnitY, Projectile.DirectionTo(Owner.MouseWorld()))) > 0.5f)
                    SoundEngine.PlaySound(FanaticalMask.NeckBreakSound, Projectile.Center);

                int[] goreTypes = new int[] { GoreID.BloodZombieChunk, GoreID.BloodZombieChunk2, GoreID.DripplerChunk, GoreID.DripplerChunk2, GoreID.DripplerChunk3, GoreID.BloodSquid4, GoreID.BloodSquid3, GoreID.BloodSquid2 };

                if (!Main.dedServ)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.DirectionTo(Owner.MouseWorld()).RotatedByRandom(MathHelper.PiOver4) * Main.rand.NextFloat(1f, 5f), Main.rand.Next(goreTypes), Main.rand.NextFloat(0.6f, 0.9f));
                    }
                }

                if (Projectile.owner == Main.myPlayer)
                {

                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), MaskPosition, MaskPosition.DirectionTo(Owner.MouseWorld()), ModContent.ProjectileType<FanaticalMaskTendril>(), (int)(TENDRIL_DAMAGE_MULTIPLIER * Projectile.damage), 0, Projectile.owner);
                    ScreenDesaturation.desaturationOverride = 0f;
                    GoScary();
                }
            }
        }
    }

    public class FanaticalMaskTendril : ModProjectile
    {
        public override string Texture => AssetDirectory.EarlyGameMisc + "FanaticalMask_Tendril";

        public Player Owner => Main.player[Projectile.owner];
        public Vector2 CorePosition => Owner.Center - Vector2.UnitY * 8f * Owner.gravDir + Vector2.UnitX * 6 * Owner.direction;
        public float Completion => (33 - Projectile.timeLeft) / 33f;

        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Blood Tendril");
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = 26;
            Projectile.height = 26;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 33;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = Projectile.timeLeft + 1;
        }

        public override bool ShouldUpdatePosition() => false;
        public override bool? CanCutTiles() => false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float grug = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.Zero) * 120f, 20f, ref grug);
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            // Kill the projectile if the player dies or gets crowd controlled
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            if (Main.rand.NextFloat() * 1.5f > Completion)
            {
                Vector2 dustCenter = CorePosition + Main.rand.NextVector2Circular(4f, 4f);

                dustCenter += Projectile.velocity.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-1f, 1f) * 11f;

                int dustCount = Main.rand.Next(2, 7);
                for (int i = 0; i < dustCount; i++)
                {
                    Vector2 dustSpeed = Projectile.velocity.RotatedByRandom(MathHelper.PiOver4 * 0.56f) * Main.rand.NextFloat(1f, 6f);
                    Dust.NewDustPerfect(dustCenter, DustID.Blood, dustSpeed, Scale: Main.rand.NextFloat(1f, 1.4f));
                }
            }

            Projectile.Center = CorePosition;
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, 0f);
            player.heldProj = Projectile.whoAmI;
            player.SetDummyItemTime(2);
            if (player.mount.Active)
                player.mount.Dismount(player);

            player.SetHeadRotation(Projectile.velocity.ToRotation() + (player.direction == -1 ? MathHelper.Pi : 0));
        }

        public CurveSegment Extend = new CurveSegment(SineOutEasing, 0f, 1f, 0.25f);
        public CurveSegment GoDownSlow = new CurveSegment(PolyInEasing, 0.3f, 1.25f, -0.4f);
        public CurveSegment Unextend = new CurveSegment(PolyOutEasing, 0.67f, 0.85f, -0.7f, 2.5f);

        public float GetExtension() => FablesUtils.PiecewiseAnimation((33 - Projectile.timeLeft) / 33f, new CurveSegment[] { Extend, GoDownSlow, Unextend });

        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            bool left = player.direction * player.gravDir == -1;
            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;

            Vector2 origin = new(6, tex.Height / 2);
            float rotation = Projectile.velocity.ToRotation();

            Vector2 squish = new Vector2(GetExtension(), Math.Min(1, 2f - GetExtension()));

            if (left)
            {
                origin.X = tex.Width - origin.X;
                rotation += MathHelper.Pi;
            }


            Main.EntitySpriteDraw(tex, player.GetHeadRotationOrigin() - Main.screenPosition, null, lightColor, rotation, origin, squish, left ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.numHits == 0)
            {
                Owner.QuickSpawnItem(Projectile.GetSource_FromThis(), ItemID.Star);
            }

            for (int j = 0; j < 3; j++)
            {
                Vector2 dustCenter = target.Center + Main.rand.NextVector2Circular(4f, 4f);
                dustCenter += Projectile.velocity.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-1f, 1f) * 11f;

                int dustCount = Main.rand.Next(2, 7);
                for (int i = 0; i < dustCount; i++)
                {
                    Vector2 dustSpeed = Projectile.velocity.RotatedByRandom(MathHelper.PiOver4 * 0.56f) * Main.rand.NextFloat(4f, 8f);
                    Dust.NewDustPerfect(dustCenter, DustID.Blood, dustSpeed, Scale: Main.rand.NextFloat(1.3f, 2f));
                }
            }

            target.AddBuff(BuffID.Bleeding, 60 * 5);
            Vector2 knockbac = Projectile.DirectionTo(target.Center) * 13f * (float)Math.Pow(target.knockBackResist, 0.4f);

            if (Main.netMode == NetmodeID.SinglePlayer)
                target.velocity += knockbac;

            else
            {
                KnockbackNPCPacket packet = new KnockbackNPCPacket(target.whoAmI, knockbac);
                packet.Send();
            }
        }
    }


    public class FanaticalMaskGlobule : ModProjectile
    {
        public override string Texture => AssetDirectory.EarlyGameMisc + "FanaticalMask_Projectile";

        public Player Owner => Main.player[Projectile.owner];

        public override void SetStaticDefaults()
        {
            DisplayName.SetDefault("Blood Cell");
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 9;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;
            Main.projFrames[Projectile.type] = 5;
        }

        public override void SetDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 60;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.frame = Main.rand.Next(Main.projFrames[Type]);
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.scale = 0.55f + 0.4f * (float)Math.Pow(Projectile.timeLeft / 60f, 0.5f);


            if (Main.rand.NextBool())
            {
                Vector2 dustCenter = Projectile.Center - Projectile.velocity * 0.5f + Main.rand.NextVector2Circular(4f, 4f);

                Vector2 velocityDirection = Projectile.velocity.SafeNormalize(Vector2.Zero);
                dustCenter += velocityDirection.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-1f, 1f) * 4f;

                int dustCount = Main.rand.Next(1, 3);
                for (int i = 0; i < dustCount; i++)
                {
                    Vector2 dustSpeed = -velocityDirection.RotatedByRandom(MathHelper.PiOver4 * 0.56f) * Main.rand.NextFloat(0f, 2f);
                    Dust.NewDustPerfect(dustCenter, DustID.Blood, dustSpeed, Scale: Main.rand.NextFloat(0.7f, 1f));
                }
            }

            Projectile.frameCounter++;
            if (Projectile.frameCounter > 7)
                Projectile.frame++;
            Projectile.frame %= Main.projFrames[Type];


            var target = Main.npc.Where(n => n.active &&
            n.CanBeChasedBy(Projectile) &&
            !n.townNPC &&
            Vector2.Distance(n.Center, Projectile.Center) < 200 &&
            Vector2.Dot(Projectile.DirectionTo(n.Center), Projectile.velocity.SafeNormalize(Vector2.Zero)) > 0.5f
            ).OrderBy(n => Vector2.Distance(n.Center, Projectile.Center)).FirstOrDefault();
            if (target != default)
            {
                Vector2 direction = (target.Center - Projectile.Center).SafeNormalize(Vector2.One) * 10f;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, direction, 0.05f);
            }

            Projectile.velocity.Y += (float)Math.Pow((60 - Projectile.timeLeft) / 60f, 2.5f) * 2f;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y, 13);

        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex = TextureAssets.Projectile[Type].Value;
            Texture2D streakBloomTex = ModContent.Request<Texture2D>("CalamityFables/Particles/StreakBloom").Value;

            Color bloomColor = Color.Red with { A = 120 };
            Vector2 bloomSquish = new Vector2(1f, 0.7f) * Projectile.scale;
            Main.EntitySpriteDraw(streakBloomTex, Projectile.Center - Main.screenPosition, null, bloomColor, Projectile.rotation, streakBloomTex.Size() / 2, bloomSquish, 0, 0);


            Rectangle frame = new Rectangle(0, tex.Height / 5 * Projectile.frame, tex.Width, tex.Height / 5 - 2);
            for (int k = Projectile.oldPos.Length - 1; k >= 0; k--)
            {
                Vector2 drawPos = Projectile.oldPos[k] + Projectile.Size / 2;
                float drawOpacity = 0.6f * (1 - (k / (float)(Projectile.oldPos.Length - 1)));
                if (k == 0)
                {
                    drawOpacity = 1f;
                }

                Color drawColor = Color.Lerp(lightColor, (k == 0 ? Color.White : Color.DarkRed), 0.6f) * drawOpacity;

                Main.EntitySpriteDraw(tex, drawPos - Main.screenPosition, frame, drawColor, Projectile.rotation, frame.Size() / 2, Projectile.scale, 0, 0);
            }

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Owner.heldProj >= 0 && Main.projectile[Owner.heldProj].ModProjectile is FanaticalMaskProjectile)
            {
                FanaticalMaskProjectile mask = Main.projectile[Owner.heldProj].ModProjectile as FanaticalMaskProjectile;

                bool previouslyUncharged = mask.BloodCharge < 1;
                mask.BloodCharge += FanaticalMaskProjectile.BLOODCHARGEPERHIT;

                if (previouslyUncharged && mask.BloodCharge >= 1)
                {
                    SoundEngine.PlaySound(FanaticalMask.FullChargeSound);
                    mask.VignetteStrenghtenTimer = 1f;
                }
            }

            for (int j = 0; j < 3; j++)
            {
                Vector2 dustCenter = target.Center + Main.rand.NextVector2Circular(2f, 2f);
                dustCenter += Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-1f, 1f) * 7f;

                int dustCount = Main.rand.Next(2, 7);
                for (int i = 0; i < dustCount; i++)
                {
                    Vector2 dustSpeed = Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedByRandom(MathHelper.PiOver4 * 0.56f) * Main.rand.NextFloat(4f, 8f);
                    Dust.NewDustPerfect(dustCenter, DustID.Blood, dustSpeed, Scale: Main.rand.NextFloat(1.3f, 2f));
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.NPCDeath11 with { MaxInstances = 0 }, Projectile.Center);

            int dustCount = Main.rand.Next(2, 6);
            for (int i = 0; i < dustCount; i++)
            {
                Vector2 dustSpeed = Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(0f, 2f);
                dustSpeed += Projectile.velocity * 0.5f;
                Dust.NewDustPerfect(Projectile.Center, DustID.Blood, dustSpeed, Scale: Main.rand.NextFloat(1f, 1.4f));
            }

        }
    }
}