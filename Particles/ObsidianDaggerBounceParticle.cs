using CalamityFables.Content.Items.CrabulonDrops;
using CalamityFables.Content.Items.EarlyGameMisc;
using Microsoft.Xna.Framework.Audio;

namespace CalamityFables.Particles
{
    public class ObsidianDaggerBounceParticle : Particle
    {
        public override string Texture => AssetDirectory.EarlyGameMisc + "ObsidianThrowingDaggerSilouette";
        public override bool UseCustomDraw => true;
        public override bool SetLifetime => true;

        public bool hitTarget;
        public float hue;

        public ObsidianDaggerBounceParticle(Projectile dagger, int lifetime = 40)
        {
            hitTarget = dagger.numHits > 0;
            hue = (dagger.whoAmI / 0.21f - Main.GlobalTimeWrappedHourly * 2f) % 1;

            Position = dagger.Center;
            Scale = dagger.scale;
            Color = Color.White;
            Velocity = dagger.velocity;
            Rotation = dagger.rotation;
            Lifetime = lifetime;

            if (!hitTarget)
            {
                Lifetime = 120;

                //Bounce back
                Velocity.X *= -Main.rand.NextFloat(0.1f, 0.5f);
                if (Math.Abs(Velocity.X) < 1f)
                    Velocity.X = (Main.rand.NextBool() ? -1 : 1) * Main.rand.NextFloat(1f, 3f);

                Velocity.Y = -Main.rand.NextFloat(3.5f, 7f);
            }

            else
            {
                Lifetime = 20;
                Velocity *= 0.15f;
                FrontLayer = false;
            }
                
        }

        public override void Update()
        {
            //Just slow down and sink into the target
            if (hitTarget)
            {
                Velocity *= 0.97f;
            }

            //Bounce back and spin
            else
            {
                Rotation += Velocity.X * 0.16f;
                Velocity.Y += 0.3f;
                Velocity.X *= 0.98f;

                Scale *= 0.996f;
            }

            hue += 0.02f;

            Color = Lighting.GetColor(Position.ToTileCoordinates());
        }

        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            Texture2D texture = ParticleHandler.GetTexture(Type);
            float opacity = 1 - MathF.Pow(LifetimeCompletion, 2f);
            Color drawColor = Main.hslToRgb(hue % 1, 0.6f, 0.6f);

            if (!hitTarget)
                drawColor = Color.Lerp(Color, drawColor, opacity + 0.1f);

            spriteBatch.Draw(texture, Position - basePosition, null, drawColor * opacity, Rotation, texture.Size() * 0.5f, Scale, SpriteEffects.None, 0f);

            if (!hitTarget)
            {
                texture = TextureAssets.Projectile[ModContent.ProjectileType<ObsidianThrowingDaggerProj>()].Value;
                opacity *= Utils.GetLerpValue(0f, 0.2f, LifetimeCompletion, true);

                spriteBatch.Draw(texture, Position - basePosition, null, Color * opacity, Rotation, texture.Size() * 0.5f, Scale, SpriteEffects.None, 0f);

            }
        }
    }
}
