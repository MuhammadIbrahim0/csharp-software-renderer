namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class Edge
    {
        private float _x;
        private float _slope;
        private int _yStart;
        private int _yEnd;

        public float X => _x;
        public int YStart => _yStart;
        public int YEnd => _yEnd;

        public Edge(Vertex minYVert, Vertex maxYVert)
        {
            _yStart = (int)MathF.Ceiling(minYVert.Y);
            _yEnd = (int)MathF.Ceiling(maxYVert.Y);

            int distY = (int)(maxYVert.Y - minYVert.Y);
            int distX = (int)(maxYVert.X - minYVert.X);

            float yPrestep = (float)_yStart - minYVert.Y;
            _slope = (float)distX / distY;            
            _x = minYVert.X + yPrestep * _slope;
        }

        public void Step() 
        {
            _x += _slope;
        }
    }
}
