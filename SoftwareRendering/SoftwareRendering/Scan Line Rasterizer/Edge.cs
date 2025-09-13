using System.Numerics;

namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class Edge
    {
        private float _x;
        private float _slope;
        private int _yStart;
        private int _yEnd;

        private Vector4 _color;
        private Vector4 _colorStep;

        public float X => _x;
        public int YStart => _yStart;
        public int YEnd => _yEnd;
        public Vector4 Color => _color;

        public Edge(Gradient gradient, Vertex min, Vertex max, int minIndex)
        {
            _yStart = (int)MathF.Ceiling(min.Y);
            _yEnd = (int)MathF.Ceiling(max.Y);

            int distY = (int)(max.Y - min.Y);
            int distX = (int)(max.X - min.X);

            float yPrestep = (float)_yStart - min.Y;
            _slope = (float)distX / distY;            
            _x = min.X + yPrestep * _slope;

            float xPrestep = _x - min.X;

            _color = (gradient.Color(minIndex) + (gradient.YStep * yPrestep)) + (gradient.XStep * xPrestep);
            _colorStep = gradient.YStep + gradient.XStep * _slope;
        }

        public void Step() 
        {
            _x += _slope;
            _color += _colorStep;
        }
    }
}
