namespace CalamityFables.Particles
{
    public class ElectricArcPrimAboveTiles : ElectricArcPrim
    {
        public override DrawhookLayer layer => DrawhookLayer.AboveNPCs;
        public ElectricArcPrimAboveTiles(Vector2 start, Vector2 end, Vector2 leaning, float thickness) : base(start, end, leaning, thickness)
        {
        }

        public ElectricArcPrimAboveTiles(Vector2 start, Vector2 end, Vector2 controlA, Vector2 controlB, float thickness) : base(start, end, controlA, controlB, thickness)
        {
        }

        public ElectricArcPrimAboveTiles(BezierCurve arcCurve, float thickness) : base(arcCurve, thickness)
        {
        }
    }
}
