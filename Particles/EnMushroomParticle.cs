using CalamityFables.Content.Items.CrabulonDrops;

namespace CalamityFables.Particles
{
    public class EnMushroomParticle : Particle
    {
        public override string Texture => "CalamityFables/Particles/EnMushroom";
        public override bool UseCustomDraw => true;
        public override bool SetLifetime => true;

        public int frame;
        public float frameCounter;

        public EnMushroomParticle(Vector2 position, Vector2 velocity, int lifetime = 40)
        {
            Position = position;
            Color = Color.White;
            Velocity = velocity;

            Variant = Main.rand.Next(10);
            frame = Main.rand.Next(8);

            Lifetime = lifetime;
            Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            Scale = Main.rand.NextFloat(1f, 1.3f);
        }

        public override void Update()
        {
            Rotation += Velocity.X * 0.03f;
            Velocity.Y += 0.2f;
            //Velocity.X *= 0.98f;
            Scale *= 0.995f;
            Color = Lighting.GetColor(Position.ToTileCoordinates());

            frameCounter += 0.2f;
            if (frameCounter > 1)
            {
                frameCounter = 0;
                frame++;
                if (frame >= 8)
                    frame = 0;
            }

            Vector2 oldVelocity = Velocity;
            Velocity = Collision.TileCollision(Position - Vector2.One * 5, Velocity, 10, 10);

            if (oldVelocity != Velocity)
                Bounce(oldVelocity);
        }

        public void Bounce(Vector2 oldVelocity)
        {
            bool strongBounce = oldVelocity.Length() > 4f && Math.Abs(oldVelocity.Y) > 2.2f;

            if (strongBounce)
            {
                Rotation += Main.rand.NextFloat(0.1f, 0.4f);
                frame += Main.rand.Next(4);

                if (frame >= 8)
                    frame -= 8;

                SoundStyle sound = Main.rand.NextBool(8) ? SoundID.GlommerBounce : SoundID.Item174;
                SoundEngine.PlaySound(sound with { MaxInstances = 0 }, Position);
            }


            if (Velocity.X == oldVelocity.X && Math.Abs(oldVelocity.Y) > 2.2f && Main.rand.NextBool())
                Velocity.X *= -1;

            if (Velocity.Y != oldVelocity.Y)
                Velocity.Y = -oldVelocity.Y * Main.rand.NextFloat(0.2f, 0.7f);
        }

        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            Texture2D texture = ParticleHandler.GetTexture(Type);
            float opacity = Utils.GetLerpValue(0f, 15, Lifetime - Time, true);
            Rectangle crop = texture.Frame(11, 8, Variant, frame, -2, -2);
            spriteBatch.Draw(texture, Position - basePosition, crop, Color * opacity, Rotation, crop.Size() * 0.5f, Scale, SpriteEffects.None, 0f);

            if (Variant > 3)
            {
                texture = ModContent.Request<Texture2D>(Texture + "Glow").Value;
                spriteBatch.Draw(texture, Position - basePosition, crop, Color.White * opacity, Rotation, crop.Size() * 0.5f, Scale, SpriteEffects.None, 0f);
            }
        }
    }
}
