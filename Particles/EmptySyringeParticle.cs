using CalamityFables.Content.Items.CrabulonDrops;

namespace CalamityFables.Particles
{
    public class EmptySyringeParticle : Particle
    {
        public override string Texture => "CalamityFables/Particles/EmptySyringe";
        public override bool UseCustomDraw => true;
        public override bool SetLifetime => true;

        public bool hitTarget;

        public EmptySyringeParticle(SyringeGunDart dart, int lifetime = 40)
        {
            hitTarget = dart.Projectile.numHits > 0;

            Position = dart.Projectile.Center;
            Scale = dart.Projectile.scale;
            Color = Color.White;
            Velocity = dart.Projectile.velocity;
            Rotation = dart.Projectile.rotation;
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
            if (hitTarget)
            {
                Velocity *= 0.97f;
                Scale *= 0.98f;
            }

            else
            {
                Rotation += Velocity.X * 0.06f;
                Velocity.Y += 0.3f;
                Velocity.X *= 0.98f;

                Scale *= 0.99f;
            }

            Color = Lighting.GetColor(Position.ToTileCoordinates());
        }

        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            Texture2D texture = ParticleHandler.GetTexture(Type);
            float opacity = 1 - MathF.Pow(LifetimeCompletion, 2f);

            spriteBatch.Draw(texture, Position - basePosition, null, Color * opacity, Rotation, texture.Size() * 0.5f, Scale, SpriteEffects.None, 0f);
        }
    }
}
