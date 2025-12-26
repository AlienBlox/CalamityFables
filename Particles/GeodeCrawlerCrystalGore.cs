namespace CalamityFables.Particles
{
    // Gores are frustratingly rigid, and do not allow me to change colors in the same way as dusts or other entities, hence the usage of this particle.
    public class GeodeCrawlerCrystalGore : Particle
    {
        public override string Texture => $"{AssetDirectory.Assets}Gores/GeodeCrawlerCrystal_Gore{Variant + 1}";

        public override bool UseCustomDraw => true;

        public GeodeCrawlerCrystalGore(Vector2 position, Vector2 speed, Color color, float scale = 1f)
        {
            Position = position;
            Scale = scale;
            Color = color;
            Velocity = speed;
            Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            Lifetime = 180;
            Variant = Main.rand.Next(4);
        }

        public override void Update()
        {
            Lifetime = 180;
            Velocity = Collision.TileCollision(Position, Velocity + Vector2.UnitY * 0.3f, 6, 6);
            if (Velocity.Y == 0f)
                Velocity.X = 0f;
            if (Time >= Lifetime)
                Kill();

            // SPIN 2 WIN.
            Rotation += Velocity.X * 0.02f;
        }

        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            float opacity = Utils.GetLerpValue(0f, -180f, Time - Lifetime, true);
            Color lightColor = Lighting.GetColor(Position.ToTileCoordinates());
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            Texture2D highlight = ModContent.Request<Texture2D>($"{AssetDirectory.Assets}Gores/GeodeCrawlerCrystalHighlight_Gore{Variant + 1}").Value;
            spriteBatch.Draw(texture, Position - basePosition, null, Color.MultiplyRGBA(lightColor) * opacity, Rotation, texture.Size() * 0.5f, Scale, 0, 0);
            spriteBatch.Draw(texture, Position - basePosition, null, Color.MultiplyRGBA(lightColor) with { A = 25 } * opacity, Rotation, texture.Size() * 0.5f, Scale, 0, 0);
            spriteBatch.Draw(highlight, Position - basePosition, null, lightColor * opacity * 0.6f, Rotation, texture.Size() * 0.5f, Scale, 0, 0);
        }
    }
}
