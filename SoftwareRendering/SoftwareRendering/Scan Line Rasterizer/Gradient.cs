using System.Numerics;

namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class Gradient
    {
        Vector2[] _textCoord;
        float[] _oneOverZ;

        Vector2 _textCoordXStep;
        Vector2 _textCoordYStep;
        float _oneOverZXStep;
        float _oneOverZYStep;

        public Vector2 TextCoord(int index) => _textCoord[index];
        public Vector2 TextCoordXStep => _textCoordXStep;
        public Vector2 TextCoordYStep => _textCoordYStep;
        public float OneOverZ(int index) => _oneOverZ[index];
        public float OneOverZXStep => _oneOverZXStep;
        public float OneOverZYStep => _oneOverZYStep;

        public Gradient(Vertex min, Vertex mid, Vertex max) 
        {
            float dx = (mid.X - max.X) * (min.Y - max.Y) - (min.X - max.X) * (mid.Y - max.Y);
            float oneOverDx = 1.0f / dx;
            float oneOverDy = -oneOverDx;

            _oneOverZ = new float[3];
            _oneOverZ[0] = 1.0f / min.W;
            _oneOverZ[1] = 1.0f / mid.W;
            _oneOverZ[2] = 1.0f / max.W;

            _textCoord = new Vector2[3];
            _textCoord[0] = min.TextCoord * _oneOverZ[0];
            _textCoord[1] = mid.TextCoord * _oneOverZ[1];
            _textCoord[2] = max.TextCoord * _oneOverZ[2];

            _textCoordXStep = ((_textCoord[1] - _textCoord[2]) * (min.Y - max.Y) - (_textCoord[0] - _textCoord[2]) * (mid.Y - max.Y)) * oneOverDx;
            _textCoordYStep = ((_textCoord[1] - _textCoord[2]) * (min.X - max.X) - (_textCoord[0] - _textCoord[2]) * (mid.X - max.X)) * oneOverDy;

            _oneOverZXStep = ((_oneOverZ[1] - _oneOverZ[2]) * (min.Y - max.Y) - (_oneOverZ[0] - _oneOverZ[2]) * (mid.Y - max.Y)) * oneOverDx;
            _oneOverZYStep = ((_oneOverZ[1] - _oneOverZ[2]) * (min.X - max.X) - (_oneOverZ[0] - _oneOverZ[2]) * (mid.X - max.X)) * oneOverDy;
        }
    }
}
