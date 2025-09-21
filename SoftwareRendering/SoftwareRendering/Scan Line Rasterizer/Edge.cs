using System.Numerics;

namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class Edge
    {
        private float _x;
        private float _slope;
        private int _yStart;
        private int _yEnd;

        private Vector2 _textCoord;
        private Vector2 _textCoordStep;

        private float _oneOverZ;
        private float _oneOverZStep;

        private float _depth;
        private float _depthStep;


        public float X => _x;
        public int YStart => _yStart;
        public int YEnd => _yEnd;
        public Vector2 TextCoord => _textCoord;
        public float OneOverZ => _oneOverZ;
        public float Depth => _depth;

        public Edge(Gradient gradient, Vertex min, Vertex max, int minIndex)
        {
            _yStart = (int)MathF.Ceiling(min.Y);
            _yEnd = (int)MathF.Ceiling(max.Y);

            int distY = (int)(max.Y - min.Y);
            int distX = (int)(max.X - min.X);

            float yPrestep = (float)_yStart - min.Y;
            _slope = distY == 0 ? 0 : (float)distX / distY;
            _x = min.X + yPrestep * _slope;

            float xPrestep = _x - min.X;

            _textCoord = (gradient.TextCoord(minIndex) + (gradient.TextCoordYStep * yPrestep)) + (gradient.TextCoordXStep * xPrestep);
            _textCoordStep = gradient.TextCoordYStep + gradient.TextCoordXStep * _slope;

            _oneOverZ = (gradient.OneOverZ(minIndex) + (gradient.OneOverZYStep * yPrestep)) + (gradient.OneOverZXStep * xPrestep);
            _oneOverZStep = gradient.OneOverZYStep + gradient.OneOverZXStep * _slope;

            _depth = (gradient.Depth(minIndex) + (gradient.DepthYStep * yPrestep)) + (gradient.DepthXStep * xPrestep);
            _depthStep = gradient.DepthYStep + gradient.DepthXStep * _slope;
        }

        public void Step() 
        {
            _x += _slope;
            _textCoord += _textCoordStep;
            _depth += _depthStep;
        }
    }
}
