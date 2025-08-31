using SoftwareRendering.Transform;
using System.Drawing.Drawing2D;
using System.Numerics;
using System.Runtime.Intrinsics;

namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class Vertex
    {
        Vector4 _pos;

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

        public Vertex(float x, float y) 
        {
            _pos = new Vector4(x, y, 0.0f, 1.0f);
        }

        public Vertex(float x, float y, float z)
        {
            _pos = new Vector4(x, y, z, 1.0f);
        }


        public Vertex(Vector4 pos)
        {
            _pos = pos;
        }

        public Vertex Transform(Matrix4x4 transform) 
        {
            return TransformHelper.Transform(_pos, transform);
            //return new Vertex(Vector4.Transform(_pos, transform));
        }

        public Vertex PrespectiveDivide()
        {
            return new Vertex(TransformHelper.PrespectiveDivide(_pos));
        }
    }
}
