using SoftwareRendering.SharedData;
using SoftwareRendering.Transform;
using System.Numerics;

namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class ScanLineRasterizer
    {
        private int[] _scanBuffer;
        public ScanLineRasterizer(int height)
        {
            _scanBuffer = new int[height * 2];
        }

        public void DrawScanBuffer(int coordY, int minX, int maxX)
        {
            _scanBuffer[coordY * 2    ] = minX;
            _scanBuffer[coordY * 2 + 1] = maxX;
        }

        public void FillShape(Bitmap bitmap, int minY, int maxY) 
        {
            for (int y = minY; y <= maxY; y++)
            {
                int minX = _scanBuffer[y * 2    ];
                int maxX = _scanBuffer[y * 2 + 1];

                for (int x = minX; x <= maxX; x++)
                {
                    bitmap.SetPixel(x, y, Color.White);
                }
            }
        }

        public void ScanTriangle(Vertex[] triangle, Bitmap imgBitmap)
        {
            Matrix4x4 screenSpaceTransform = TransformHelper.InitScreenSpaceTransfrom(
                halfWidth: ((float)SharedConstants.PictureSizeX - 1.0f) / 2.0f,
                halfHight: ((float)SharedConstants.PictureSizeY - 1.0f) / 2.0f);
            Vertex[] screenSpaceTriangle = new Vertex[] { triangle[0].Transform(screenSpaceTransform).PrespectiveDivide(),
            triangle[1].Transform(screenSpaceTransform).PrespectiveDivide(),
            triangle[2].Transform(screenSpaceTransform).PrespectiveDivide()};
            Array.Sort(screenSpaceTriangle, (v1, v2) => v1.Y.CompareTo(v2.Y));
            Vertex max = screenSpaceTriangle[2];
            Vertex mid = screenSpaceTriangle[1];
            Vertex min = screenSpaceTriangle[0];

            int handednesss = IsOnLeft(min, max, mid) ? 0 : 1;

            ScanConvertLine(min, max, handednesss);
            ScanConvertLine(mid, max, 1 - handednesss);
            ScanConvertLine(min, mid, 1 - handednesss);

            FillShape(imgBitmap, (int)MathF.Ceiling(min.Y), (int)MathF.Ceiling(max.Y));
        }

        private static bool IsOnLeft(Vertex lineStart, Vertex lineEnd, Vertex point)
        {
            //Calculates Signed Area of Parallelogram formed by lineStart => lineEnd and lineStart => point
            float crossProduct = (lineEnd.X - lineStart.X) * (point.Y - lineStart.Y)
                               - (lineEnd.Y - lineStart.Y) * (point.X - lineStart.X);
            return crossProduct < 0; 
        }

        private void ScanConvertLine(Vertex minYVertex, Vertex maxYVertex, int handedness) 
        {
            int yStart  = (int)MathF.Ceiling(minYVertex.Y);
            int yEnd    = (int)MathF.Ceiling(maxYVertex.Y);
            int xStart  = (int)MathF.Ceiling(minYVertex.X);
            int xEnd    = (int)MathF.Ceiling(maxYVertex.X);

            int distY = (int)(maxYVertex.Y - minYVertex.Y);
            int distX = (int)(maxYVertex.X - minYVertex.X);

            if (distY <= 0)
            {
                return;
            }

            float slope = (float)distX / distY;
            float yPrestep = (float)yStart - minYVertex.Y;
            float currX = minYVertex.X + yPrestep * slope;

            //Simplified Bresenham's Line Drawing Algorithm
            for (int i = (int)minYVertex.Y; i < (int)maxYVertex.Y; i++)
            {
                _scanBuffer[i * 2 + handedness] = (int)MathF.Ceiling(currX);
                currX += slope;
            }
        }
    }
}
