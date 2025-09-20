using System.Numerics;
using System.Security.Cryptography;

namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class Gradient
    {
        Vector2[] textCoord;
        float[] oneOverZ;
        float[] _depth;

        Vector2 _textCoordXStep;
        Vector2 _textCoordYStep;
        float _oneOverZXStep;
        float _oneOverZYStep;
        float _depthXStep;
        float _depthYStep;

        public Vector2 TextCoord(int index) => textCoord[index];
        public Vector2 TextCoordXStep => _textCoordXStep;
        public Vector2 TextCoordYStep => _textCoordYStep;
        public float OneOverZ(int index) => oneOverZ[index];
        public float OneOverZXStep => _oneOverZXStep;
        public float OneOverZYStep => _oneOverZYStep;
        public float DepthXStep => _depthXStep;
        public float DepthYStep => _depthYStep;

        public Vector2 CalculateXStep(Vector2[] parameter, Vertex min, Vertex mid, Vertex max, float oneOverDx) 
        {
            return ((parameter[1] - parameter[2]) * (min.Y - max.Y) - (parameter[0] - parameter[2]) * (mid.Y - max.Y)) * oneOverDx;
        }

        public Vector2 CalculateYStep(Vector2[] parameter, Vertex min, Vertex mid, Vertex max, float oneOverDy)
        {
            return ((parameter[1] - parameter[2]) * (min.X - max.X) - (parameter[0] - parameter[2]) * (mid.X - max.X)) * oneOverDy;
        }

        public float CalculateXStep(float[] parameter, Vertex min, Vertex mid, Vertex max, float oneOverDx)
        {
            return ((parameter[1] - parameter[2]) * (min.Y - max.Y) - (parameter[0] - parameter[2]) * (mid.Y - max.Y)) * oneOverDx;
        }

        public float CalculateYStep(float[] parameter, Vertex min, Vertex mid, Vertex max, float oneOverDy)
        {
            return ((parameter[1] - parameter[2]) * (min.X - max.X) - (parameter[0] - parameter[2]) * (mid.X - max.X)) * oneOverDy;
        }

        public Gradient(Vertex min, Vertex mid, Vertex max) 
        {
            float dx = (mid.X - max.X) * (min.Y - max.Y) - (min.X - max.X) * (mid.Y - max.Y);
            float oneOverDx = 1.0f / dx;
            float oneOverDy = -oneOverDx;

            oneOverZ = new float[3];
            oneOverZ[0] = 1.0f / min.W;
            oneOverZ[1] = 1.0f / mid.W;
            oneOverZ[2] = 1.0f / max.W;

            textCoord = new Vector2[3];
            textCoord[0] = min.TextCoord * oneOverZ[0];
            textCoord[1] = mid.TextCoord * oneOverZ[1];
            textCoord[2] = max.TextCoord * oneOverZ[2];

            _textCoordXStep = CalculateXStep(textCoord, min, mid, max, oneOverDx);
            _textCoordYStep = CalculateYStep(textCoord, min, mid, max, oneOverDy); 

            _oneOverZXStep = CalculateXStep(oneOverZ, min, mid, max, oneOverDx);
            _oneOverZYStep = CalculateYStep(oneOverZ, min, mid, max, oneOverDy);
        }
    }
}
