using CalamityFables.Content.Items.CrabulonDrops;

namespace CalamityFables.Particles
{
    public class MyceliumTileConversion : Particle
    {
        public override string Texture => AssetDirectory.Particles + "MyceliumMoldPlacement";
        public override bool UseCustomDraw => true;
        public override bool SetLifetime => true;

        Point tilePosition;
        short xFrameOffset = 0;
        short yFrameOffset = 0;

        float fuel;

        public MyceliumTileConversion(Point tilePosition, float fuel)
        {
            //This particle uses specific shit to the client so we just cut it off here to avoid errors
            if (Main.dedServ)
                return;

            Position = tilePosition.ToWorldCoordinates(0, 0);
            Velocity = Vector2.Zero;
            this.tilePosition = tilePosition;

            Tile tile = Main.tile[tilePosition];

            xFrameOffset = tile.TileFrameX;
            yFrameOffset = tile.TileFrameY;

            Main.instance.TilesRenderer.GetTileDrawData(tilePosition.X, tilePosition.Y, tile, (ushort)tile.TileType, ref xFrameOffset, ref yFrameOffset, out _, out _, out _, out _, out int frameXExtra, out int frameYExtra, out _, out _, out _, out _);
            xFrameOffset += (short)frameXExtra;
            yFrameOffset += (short)frameYExtra;

            Lifetime = (int)(50 - fuel * 35);
            FrontLayer = false;
        }

        public override void Update()
        {
            if (Lifetime - Time == 10)
            {
                for (int i = 0; i < 4; i++)
                {
                    Vector2 center = Position + Vector2.One * 8f;
                    Rectangle aroundTile = FablesUtils.RectangleFromVectors(center - Vector2.One * 9f, center + Vector2.One * 9f);
                    Vector2 position = (center + Main.rand.NextVector2CircularEdge(20f, 20f)).ClampInRect(aroundTile);


                    Dust d = Dust.NewDustPerfect(position, DustID.FoodPiece, Vector2.Zero, 0, Color.CornflowerBlue with { A = 0 }, Main.rand.NextFloat(1f, 2f));
                    d.velocity = Vector2.Zero;
                    d.noGravity = true;
                }
            }

        }

        public override void CustomDraw(SpriteBatch spriteBatch, Vector2 basePosition)
        {
            Texture2D texture = ParticleHandler.GetTexture(Type);
            Rectangle frame = new Rectangle(xFrameOffset, yFrameOffset, 16, 16);
            Color color = Lighting.GetColor(tilePosition);
            color = Color.Lerp(color, Color.RoyalBlue, 0.6f);
            color *= (1 - LifetimeCompletion);
            color.A = 0;

            spriteBatch.Draw(texture, Position - basePosition, frame, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0);
            spriteBatch.Draw(texture, Position - basePosition, frame, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0);
        }
    }
}
