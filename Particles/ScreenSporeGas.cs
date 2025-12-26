using CalamityFables.Content.Boss.MushroomCrabBoss;

namespace CalamityFables.Particles
{
    public class ScreenSporeGas : ScreenParticle
    {
        public override string Texture => AssetDirectory.Particles + "MediumSmoke";

        public int counter;
        public float Spin;

        public override bool SetLifetime => false;
        public override int FrameVariants => 3;
        public override bool Important => true;


        public ScreenSporeGas(Vector2 position, Vector2 velocity, float scale, float rotationSpeed = 0f, float parallax = 0f)
        {
            Position = position;
            Velocity = velocity;
            Scale = scale;
            counter = Main.rand.Next(80);
            Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            Spin = rotationSpeed;
            Variant = Main.rand.Next(3);

            OriginalScreenPosition = Main.screenPosition;
            ParallaxRatio = parallax;
            WrapHorizontal = true;
        }

        public override void Update()
        {
            Rotation += Spin * ((Velocity.X > 0) ? 1f : -1f);

            //Fly up
            if (Velocity.Y > -2 && counter > 140)
                Velocity.Y -= 0.05f * Math.Min(1f, (counter - 140) / 60f);

            //Fade out
            if (counter > 100)
            {
                Scale += 0.01f;
                counter += 2;
            }
            else
            {
                Scale *= 0.985f;
                counter += 4;
            }
            //Dissapear
            if (counter >= 255)
                Kill();


            Lighting.AddLight(Position, Color.ToVector3() * 5.5f);

            //Slowly fade in
            float opacity = 0.1f + 0.15f * Math.Min(1f, counter / 90f);
            opacity *= 0.4f + 0.6f * (1 - ParallaxRatio);

            Color = new Color(30, 32, 176) * opacity;
            Color.A = (byte)(Math.Min(Color.A * 0.5f, 80)); //Color is always at least a bit glowy

            //Fade off in terms of opacity
            if (counter > 150)
                Color *= (float)Math.Pow(1 - (counter - 150) / 105f, 1.2f);

            //Slightly turn into the bg color
            Color backgroundColor = Lighting.GetColor(Position.ToTileCoordinates());
            Color = Color.Lerp(Color, Color.MultiplyRGBA(backgroundColor), 0.7f);

            //Start bright and fade away
            if (counter < 150)
            {
                byte oldA = Color.A;
                Color *= 1 + 2f * (float)Math.Pow(1 - counter / 150f, 4);
                Color.A = oldA;
            }
        }
    }
}
