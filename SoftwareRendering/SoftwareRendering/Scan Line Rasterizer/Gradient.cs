using System.Numerics;

namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class Gradient
    {
        Vector4[] _color;
        Vector4 _xStep;
        Vector4 _yStep;

        public Vector4 Color(int index) => _color[index];
        public Vector4 XStep => _xStep;
        public Vector4 YStep => _yStep;

        public Gradient(Vertex min, Vertex mid, Vertex max) 
        {
            float dx = (mid.X - max.X) * (min.Y - max.Y) - (min.X - max.X) * (mid.Y - max.Y);
            float oneOverDx = 1.0f / dx;
            float oneOverDy = -oneOverDx;

            _color = new Vector4[3];
            _color[0] = min.Color;
            _color[1] = mid.Color;
            _color[2] = max.Color;

            _xStep = ((_color[1] - _color[2]) * (min.Y - max.Y) - (_color[0] - _color[2]) * (mid.Y - max.Y)) * oneOverDx;
            _yStep = ((_color[1] - _color[2]) * (min.X - max.X) - (_color[0] - _color[2]) * (mid.X - max.X)) * oneOverDy;
        }
    }
}
