using SoftwareRendering.Meshes;
using SoftwareRendering.SharedData;
using SoftwareRendering.Transform;
using System.Numerics;

namespace SoftwareRendering.Scan_Line_Rasterizer
{
    public class ScanLineRasterizer
    {
        private int[] _scanBuffer;
        private float[] _zBuffer;

        public ScanLineRasterizer(int width, int height)
        {
            _scanBuffer = new int[height * 2];
            _zBuffer = new float[height * width];
            ClearZBuffer();
        }

        public void ClearZBuffer() 
        {
            for (int i = 0; i < _zBuffer.Length; i++)
            {
                _zBuffer[i] = float.MaxValue;
            }
        }

        public bool ClipPolygonAxis(ref List<Vertex> polygon, int componentIndex)
        {
            List<Vertex> auxilaryList = ClipPolygonComponent(polygon, componentIndex, 1.0f);

            if (auxilaryList.Count == 0)
            {
                return false;
            }

            polygon = ClipPolygonComponent(auxilaryList, componentIndex, -1.0f);

            return polygon.Count != 0;
        }

        public List<Vertex> ClipPolygonComponent(List<Vertex> polygon, int componentIndex, float componentFactor)
        {
            List<Vertex> result = new List<Vertex>();
            Vertex previousVertex = polygon[polygon.Count - 1];
            float previousComponenet = previousVertex.GetPosition(componentIndex) * componentFactor;
            bool previousInside = previousComponenet <= previousVertex.W;

            for (int i = 0; i < polygon.Count; i++)
            {
                Vertex currenrtVertex = polygon[i];
                float currenrtComponenet = currenrtVertex.GetPosition(componentIndex) * componentFactor;
                bool currenrtInside = currenrtComponenet <= currenrtVertex.W;


                if (currenrtInside ^ previousInside) // ^ is XOR
                {
                    float resi = (previousVertex.W - previousComponenet) - (currenrtVertex.W - currenrtComponenet);
                    float lerpAmount = (previousVertex.W - previousComponenet) / resi;
                    Vertex newVertex = previousVertex.Lerp(currenrtVertex, lerpAmount);
                    result.Add(newVertex);
                }

                if (currenrtInside)
                {
                    result.Add(currenrtVertex);
                }

                previousVertex = currenrtVertex;
                previousComponenet = currenrtComponenet;
                previousInside = currenrtInside;
            }

            return result; 
        }

        public bool IsInsideViewFrustum(Vertex v)
        {
            return
                Math.Abs(v.X) <= Math.Abs(v.W) &&
                Math.Abs(v.Y) <= Math.Abs(v.W) &&
                Math.Abs(v.Z) <= Math.Abs(v.W);
        }

        public void DrawMesh(Mesh mesh, Matrix4x4 transform, FastBitmap texture, FastBitmap imgBitmap)
        {
            for (int i = 0; i < mesh.NumberOfFaces; i++)
            {
                int[] face = mesh.Face(i);
                // For now both transforms are same since we are not doing any translation or non-uniform scaling
                Vertex v1 = mesh.Vertex(face[0]).Transform(transform, transform);
                Vertex v2 = mesh.Vertex(face[1]).Transform(transform, transform);
                Vertex v3 = mesh.Vertex(face[2]).Transform(transform, transform);
                DrawTriangle(new Vertex[] { v1, v2, v3 }, texture, imgBitmap);
            }
        }

        public void DrawTriangle(Vertex[] triangle, FastBitmap texture, FastBitmap imgBitmap)
        {
            if (IsInsideViewFrustum(triangle[0]) && IsInsideViewFrustum(triangle[1]) && IsInsideViewFrustum(triangle[2]))
            {
                ScanTriangle(triangle, texture, imgBitmap);
                return;
            }

            List<Vertex> vertices = triangle.ToList<Vertex>();

            if (ClipPolygonAxis(ref vertices, 0) && ClipPolygonAxis(ref vertices, 1) && ClipPolygonAxis(ref vertices, 2))
            {
                for (int i = 1; i < vertices.Count - 1; i++)
                {
                    ScanTriangle(new Vertex[] { vertices[0], vertices[i], vertices[i + 1] }, texture, imgBitmap);
                }
            }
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

                for (int x = minX; x < maxX; x++)
                {
                    bitmap.SetPixel(x, y, Color.White);
                }
            }
        }

        public void ScanTriangle(Vertex[] triangle, FastBitmap texture, FastBitmap imgBitmap)
        {
            //Checking if triangles are not facing the camera
            if (IsOnLeft(triangle[0], triangle[1], triangle[2]))
            {
                return;
            }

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

            ScanConvertTriangle(min, mid, max, IsOnLeft(min, max, mid), texture, imgBitmap);
        }

        public void ScanConvertTriangle(Vertex min, Vertex mid, Vertex max, int handedness)
        {
            ScanConvertLine(min, max, handedness);
            ScanConvertLine(mid, max, 1 - handedness);
            ScanConvertLine(min, mid, 1 - handedness);
        }

        public void ScanConvertTriangle(Vertex min, Vertex mid, Vertex max, bool handedness, FastBitmap texture, FastBitmap bitmap)
        {
            Gradient textCoordGradient = new Gradient(min, mid, max);
            Edge minToMax = new Edge(textCoordGradient, min, max, 0);
            Edge midToMax = new Edge(textCoordGradient, mid, max, 1);
            Edge minToMid = new Edge(textCoordGradient, min, mid, 0);

            Edge left = handedness ? minToMid : minToMax;
            Edge right = handedness ? minToMax : minToMid;
            int start = minToMid.YStart;
            int end = minToMid.YEnd;
            for (int i = start; i < end; i++)
            {
                DrawScanLine(left, right, i, texture, bitmap);
                left.Step();
                right.Step();
            }

            left = handedness ? midToMax : minToMax;
            right = handedness ? minToMax : midToMax;
            start = midToMax.YStart;
            end = midToMax.YEnd;
            for (int i = start; i < end; i++)
            {
                DrawScanLine(left, right, i, texture, bitmap);
                left.Step();
                right.Step();
            }
        }

        private void DrawScanLine(Edge left, Edge right, int y, FastBitmap texture, FastBitmap bitmap)
        {
            int bitmapWidth = bitmap.Width;
            int bitmapHeight = bitmap.Height;

            // Bounds check: skip entire scanline if y is out of bounds
            if (y < 0 || y >= bitmapHeight)
                return;

            int min = (int)MathF.Ceiling(left.X);
            int max = (int)MathF.Ceiling(right.X);

            // Clamp x range to bitmap bounds
            if (min < 0) min = 0;
            if (max > bitmapWidth) max = bitmapWidth;
            if (min >= max) return;

            float xPrestep = min - left.X;

            float xDist = right.X - left.X;
            Vector2 textCoordStep = (right.TextCoord - left.TextCoord) / xDist;
            float oneOverZStep = (right.OneOverZ - left.OneOverZ) / xDist;
            float depthStep = (right.Depth - left.Depth) / xDist;
            float lightAmtStep = (right.LightAmt - left.LightAmt) / xDist;

            Vector2 textCoord = left.TextCoord + (textCoordStep * xPrestep);
            float oneOverZ = left.OneOverZ + (oneOverZStep * xPrestep);
            float depth = left.Depth + (depthStep * xPrestep);
            float lightAmt = left.LightAmt + (lightAmtStep * xPrestep);

            int textureWidth = texture.Width - 1;
            int textureHeight = texture.Height - 1;

            for (int x = min; x < max; x++)
            {
                int zBufferindex = x + y * bitmapWidth;

                if (depth < _zBuffer[zBufferindex])
                {
                    float z = 1.0f / oneOverZ;
                    // Proper texture wrapping for negative coordinates
                    float texU = ((textCoord.X * z) % 1.0f + 1.0f) % 1.0f;
                    float texV = ((textCoord.Y * z) % 1.0f + 1.0f) % 1.0f;
                    int srcCoordX = (int)(textureWidth * texU + 0.5f);
                    int srcCoordY = (int)(textureHeight * texV + 0.5f);

                    texture.GetPixel(srcCoordX, srcCoordY, out byte r, out byte g, out byte b, out byte a);
                    bitmap.SetPixel(x, y, (byte)(r * lightAmt), (byte)(g * lightAmt), (byte)(b * lightAmt), a);
                    _zBuffer[zBufferindex] = depth;
                }

                textCoord += textCoordStep;
                oneOverZ += oneOverZStep;
                depth += depthStep;
                lightAmt += lightAmtStep;
            }
        }

        private static bool IsOnLeft(Vertex lineStart, Vertex lineEnd, Vertex point)
        {
            //Calculates Signed Area of Parallelogram formed by lineStart => lineEnd and lineStart => point
            float crossProduct = (lineEnd.X - lineStart.X) * (point.Y - lineStart.Y)
                               - (lineEnd.Y - lineStart.Y) * (point.X - lineStart.X);
            return crossProduct >= 0; 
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
            for (int i = yStart; i < yEnd; i++)
            {
                _scanBuffer[i * 2 + handedness] = (int)MathF.Ceiling(currX);
                currX += slope;
            }
        }
    }
}
