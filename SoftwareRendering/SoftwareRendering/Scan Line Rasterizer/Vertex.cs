using SoftwareRendering.Transform;
using System.Drawing.Drawing2D;
using System.Numerics;
using System.Runtime.Intrinsics;

namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class Vertex
    {
        private Vector4 _pos;
        private Vector2 _textCoord;
        private Vector4 _normal;

        public float X   
        {
            get { return _pos.X; }
            set { _pos.X = value; }
        }

        public float Y
        {
            get { return _pos.Y; }
            set { _pos.Y = value; }
        }

        public float Z
        {
            get { return _pos.Z; }
            set { _pos.Z = value; }
        }

        public float W
        {
            get { return _pos.W; }
            set { _pos.W = value; }
        }

        public Vector2 TextCoord
        {
            get { return _textCoord; }
            set { _textCoord = value; }
        }

        public Vector4 Normal
        {
            get { return _normal; }
            set { _normal = value; }
        }

        public Vector4 Pos
        {
            get { return _pos; }
            set { _pos = value; }
        }

        public Vertex(float x, float y, float z, Vector2 textCoord, Vector4 normal)
        {
            _pos = new Vector4(x, y, z, 1.0f);
            _textCoord = textCoord;
            _normal = normal;
        }

        public Vertex(Vector4 pos, Vector2 textCoord, Vector4 normal)
        {
            _pos = pos;
            _textCoord = textCoord;
            _normal = normal;
        }

        public Vertex Transform(Matrix4x4 transform) 
        {
            return new Vertex(TransformHelper.Transform(_pos, transform), _textCoord, _normal);
        }

        public Vertex Transform(Matrix4x4 transform, Matrix4x4 normalTransform)
        {
            return new Vertex(TransformHelper.Transform(_pos, transform), _textCoord, TransformHelper.Transform(_normal, normalTransform));
        }

        public Vertex PrespectiveDivide()
        {
            return new Vertex(TransformHelper.PrespectiveDivide(_pos), _textCoord, _normal);
        }


        public Vertex Lerp(Vertex other, float lerpAmount)
        {
            Vector4 lerpedPosition = Vector4.Lerp(_pos, other.Pos, lerpAmount);
            Vector2 lerpedTextCoord = Vector2.Lerp(_textCoord, other.TextCoord, lerpAmount);
            Vector4 lerpedNormal = Vector4.Lerp(_normal, other.Normal, lerpAmount);
            return new Vertex(lerpedPosition, lerpedTextCoord, lerpedNormal);
        }

        public float GetPosition(int index)
        {
            switch (index) 
            {
                case 0:
                    return _pos.X;
                case 1:
                    return _pos.Y;
                case 2:
                    return _pos.Z;
                case 3:
                    return _pos.W;
            }
            return float.MaxValue;
        }
    }
}
