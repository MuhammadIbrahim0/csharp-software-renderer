using SoftwareRendering.Transform;
using System.Drawing.Drawing2D;
using System.Numerics;
using System.Runtime.Intrinsics;

namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class Vertex
    {
        Vector4 _pos;
        Vector4 _textCoord;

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

        public Vector4 Color
        {
            get { return _textCoord; }
            set { _textCoord = value; }
        }

        public Vertex(float x, float y, float z, Vector4 color)
        {
            _pos = new Vector4(x, y, z, 1.0f);
            _textCoord = color;
        }

        public Vertex(Vector4 pos, Vector4 color)
        {
            _pos = pos;
            _textCoord = color;
        }

        public Vertex Transform(Matrix4x4 transform) 
        {
            return new Vertex(TransformHelper.Transform(_pos, transform), _textCoord);
        }

        public Vertex PrespectiveDivide()
        {
            return new Vertex(TransformHelper.PrespectiveDivide(_pos), _textCoord);
        }
    }
}
