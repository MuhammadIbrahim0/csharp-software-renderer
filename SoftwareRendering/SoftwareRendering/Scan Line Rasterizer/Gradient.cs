using System.Numerics;
using System.Security.Cryptography;

namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class Gradient
    {
        Vector2[] _textCoord;
        float[] _oneOverZ;
        float[] _depth;
        float[] _lightAmt;

        Vector2 _textCoordXStep;
        Vector2 _textCoordYStep;
        float _oneOverZXStep;
        float _oneOverZYStep;
        float _depthXStep;
        float _depthYStep;
        float _lightAmtXStep;
        float _lightAmtYStep;

        public Vector2 TextCoord(int index) => _textCoord[index];
        public Vector2 TextCoordXStep => _textCoordXStep;
        public Vector2 TextCoordYStep => _textCoordYStep;
        public float OneOverZ(int index) => _oneOverZ[index];
        public float OneOverZXStep => _oneOverZXStep;
        public float OneOverZYStep => _oneOverZYStep;
        public float Depth(int index) => _depth[index];
        public float DepthXStep => _depthXStep;
        public float DepthYStep => _depthYStep;
        public float LightAmt(int index) => _lightAmt[index];
        public float LightAmtXStep => _lightAmtXStep;
        public float LightAmtYStep => _lightAmtYStep;

        public Vector2 CalculateXStep(Vector2[] interpolent, Vertex min, Vertex mid, Vertex max, float oneOverDx) 
        {
            return ((interpolent[1] - interpolent[2]) * (min.Y - max.Y) - (interpolent[0] - interpolent[2]) * (mid.Y - max.Y)) * oneOverDx;
        }

        public Vector2 CalculateYStep(Vector2[] interpolent, Vertex min, Vertex mid, Vertex max, float oneOverDy)
        {
            return ((interpolent[1] - interpolent[2]) * (min.X - max.X) - (interpolent[0] - interpolent[2]) * (mid.X - max.X)) * oneOverDy;
        }

        public float CalculateXStep(float[] interpolent, Vertex min, Vertex mid, Vertex max, float oneOverDx)
        {
            return ((interpolent[1] - interpolent[2]) * (min.Y - max.Y) - (interpolent[0] - interpolent[2]) * (mid.Y - max.Y)) * oneOverDx;
        }

        public float CalculateYStep(float[] interpolent, Vertex min, Vertex mid, Vertex max, float oneOverDy)
        {
            return ((interpolent[1] - interpolent[2]) * (min.X - max.X) - (interpolent[0] - interpolent[2]) * (mid.X - max.X)) * oneOverDy;
        }

        public Gradient(Vertex min, Vertex mid, Vertex max) 
        {
            float dx = (mid.X - max.X) * (min.Y - max.Y) - (min.X - max.X) * (mid.Y - max.Y);
            float oneOverDx = 1.0f / dx;
            float oneOverDy = -oneOverDx;

            _oneOverZ = new float[3];
            _oneOverZ[0] = 1.0f / min.W;
            _oneOverZ[1] = 1.0f / mid.W;
            _oneOverZ[2] = 1.0f / max.W;

            _depth = new float[3];
            _depth[0] = min.Z;
            _depth[1] = mid.Z;
            _depth[2] = max.Z;

            Vector4 lightDir = Vector4.Normalize(new Vector4(2, 2, -1, 0)); // Hard Coded For Now, Change Later
            _lightAmt = new float[3];
            // * 0.9f + 0.1f; so that every vertex has atleast some lighting, a naive way of doing ambientg lightining
            _lightAmt[0] = Math.Clamp(Vector4.Dot(min.Normal, lightDir), 0, 1) * 0.95f + 0.05f;
            _lightAmt[1] = Math.Clamp(Vector4.Dot(mid.Normal, lightDir), 0, 1) * 0.95f + 0.05f;
            _lightAmt[2] = Math.Clamp(Vector4.Dot(max.Normal, lightDir), 0, 1) * 0.95f + 0.05f;

            _textCoord = new Vector2[3];
            _textCoord[0] = min.TextCoord * _oneOverZ[0];
            _textCoord[1] = mid.TextCoord * _oneOverZ[1];
            _textCoord[2] = max.TextCoord * _oneOverZ[2];

            _textCoordXStep = CalculateXStep(_textCoord, min, mid, max, oneOverDx);
            _textCoordYStep = CalculateYStep(_textCoord, min, mid, max, oneOverDy); 

            _oneOverZXStep = CalculateXStep(_oneOverZ, min, mid, max, oneOverDx);
            _oneOverZYStep = CalculateYStep(_oneOverZ, min, mid, max, oneOverDy);

            _depthXStep = CalculateXStep(_depth, min, mid, max, oneOverDx);
            _depthYStep = CalculateYStep(_depth, min, mid, max, oneOverDy);

            _lightAmtXStep = CalculateXStep(_lightAmt, min, mid, max, oneOverDx);
            _lightAmtYStep = CalculateYStep(_lightAmt, min, mid, max, oneOverDy);
        }
    }
}
