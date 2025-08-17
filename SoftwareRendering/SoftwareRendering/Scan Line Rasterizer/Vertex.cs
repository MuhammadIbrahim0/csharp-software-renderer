using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class Vertex
    {
        private float _x;
        private float _y;

        public float X   
        {
            get { return _x; }
            set { _x = value; }
        }

        public float Y
        {
            get { return _y; }
            set { _y = value; }
        }

        public Vertex(float x, float y) 
        {
            _x = x;
            _y = y;
        }
    }
}
