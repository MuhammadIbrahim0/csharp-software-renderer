using System.Numerics;

namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class Gradient
    {
        Vector4[] _textCoord;
        Vector4 _xStep;
        Vector4 _yStep;

        public Vector4 TextCoord(int index) => _textCoord[index];
        public Vector4 XStep => _xStep;
        public Vector4 YStep => _yStep;

        public Gradient(Vertex min, Vertex mid, Vertex max) 
        {
            float dx = (mid.X - max.X) * (min.Y - max.Y) - (min.X - max.X) * (mid.Y - max.Y);
            float oneOverDx = 1.0f / dx;
            float oneOverDy = -oneOverDx;

            _textCoord = new Vector4[3];
            _textCoord[0] = min.TextCoord;
            _textCoord[1] = mid.TextCoord;
            _textCoord[2] = max.TextCoord;

            _xStep = ((_textCoord[1] - _textCoord[2]) * (min.Y - max.Y) - (_textCoord[0] - _textCoord[2]) * (mid.Y - max.Y)) * oneOverDx;
            _yStep = ((_textCoord[1] - _textCoord[2]) * (min.X - max.X) - (_textCoord[0] - _textCoord[2]) * (mid.X - max.X)) * oneOverDy;
        }
    }
}
