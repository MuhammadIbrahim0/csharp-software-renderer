using System.Numerics;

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
            _pos = new Vector4(x, y, 0, 1);
        }


        public Vertex(Vector4 pos)
        {
            _pos = pos;
        }

        public Vertex Transform(Matrix4x4 transform) 
        {
            return new Vertex(Vector4.Transform(_pos, transform));
        }
    }
}
