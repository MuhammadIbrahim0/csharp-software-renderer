using System;
using System.Numerics;

namespace SoftwareRendering.Meshes
{
    public class Model
    {
        private List<Vector4> _vertices { get; } = new();
        private List<Vector4> _normals { get; } = new();
        private List<Vector2> _textCoords { get; } = new();
        private List<int[]> _faces { get; } = new();
        private List<int[]> _faceTextIndex { get; } = new();
        private List<int[]> _faceNormalIndex { get; } = new();

        public List<Vector4> Vertices => _vertices;
        public List<Vector4> Normals => _normals;
        public List<Vector2> TextCoords => _textCoords;
        public List<int[]> Faces => _faces;
        public List<int[]> FaceTextIndex => _faceTextIndex;
        public List<int[]> FaceNormalIndex => _faceNormalIndex;

        public Model(string path)
        {
            foreach (var line in File.ReadLines(path))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;

                string[] parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0) continue;

                switch (parts[0])
                {
                    case "v": // Vertex
                        _vertices.Add(new Vector4(
                            float.Parse(parts[1]),
                            float.Parse(parts[2]),
                            float.Parse(parts[3]),
                            1f
                        ));
                        break;
                    case "vt": // Texture coord
                        float u = float.Parse(parts[1]);
                        float v = float.Parse(parts[2]);
                        //u = u > 1.0f ? 1 : u;
                        //v = 1.0f - (v > 1.0f ? 1.0f : v);
                        _textCoords.Add(new Vector2(u, v));
                        break;
                    case "vn": // Normal
                        _normals.Add(new Vector4(
                            float.Parse(parts[1]),
                            float.Parse(parts[2]),
                            float.Parse(parts[3]),
                            1f
                        ));
                        break;
                    case "f": // Face
                        for (int i = 0; i < parts.Length - 3; i++)
                        {
                            int[] face = new int[3];
                            int[] faceTC = new int[3];
                            int[] faceN = new int[3];
                            (face[0], faceTC[0], faceN[0]) = GetIndicesData(parts[1]);
                            (face[1], faceTC[1], faceN[1]) = GetIndicesData(parts[2 + i]);
                            (face[2], faceTC[2], faceN[2]) = GetIndicesData(parts[3 + i]);
                            _faces.Add(face);
                            _faceTextIndex.Add(faceTC);
                            _faceNormalIndex.Add(faceN);
                        }
                        break;
                }
            }
        }

        private (int, int, int) GetIndicesData(string part) {
            string[] indices = part.Split('/');
            int vIndex = int.Parse(indices[0]) - 1; // OBJ is 1-based
            int tcIndex = int.Parse(indices[1]) - 1; // OBJ is 1-based
            int nIndex = int.Parse(indices[2]) - 1; // OBJ is 1-based}
            return (vIndex, tcIndex, nIndex);
        } 
    }
}
