using System;
using System.Globalization;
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
        private List<string> _parseErrors { get; } = new();

        public List<Vector4> Vertices => _vertices;
        public List<Vector4> Normals => _normals;
        public List<Vector2> TextCoords => _textCoords;
        public List<int[]> Faces => _faces;
        public List<int[]> FaceTextIndex => _faceTextIndex;
        public List<int[]> FaceNormalIndex => _faceNormalIndex;
        public List<string> ParseErrors => _parseErrors;
        public bool HasErrors => _parseErrors.Count > 0;

        public Model(string path)
        {
            if (!File.Exists(path))
            {
                _parseErrors.Add($"File not found: {path}");
                return;
            }

            int lineNumber = 0;
            foreach (var line in File.ReadLines(path))
            {
                lineNumber++;
                try
                {
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                        continue;

                    string[] parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length == 0) continue;

                    switch (parts[0])
                    {
                        case "v":
                            ParseVertex(parts, lineNumber);
                            break;
                        case "vt":
                            ParseTextureCoord(parts, lineNumber);
                            break;
                        case "vn":
                            ParseNormal(parts, lineNumber);
                            break;
                        case "f":
                            ParseFace(parts, lineNumber);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _parseErrors.Add($"Line {lineNumber}: Unexpected error - {ex.Message}");
                }
            }
        }

        private void ParseVertex(string[] parts, int lineNumber)
        {
            if (parts.Length < 4)
            {
                _parseErrors.Add($"Line {lineNumber}: Vertex requires at least 3 coordinates, got {parts.Length - 1}");
                return;
            }

            if (!TryParseFloat(parts[1], out float x) ||
                !TryParseFloat(parts[2], out float y) ||
                !TryParseFloat(parts[3], out float z))
            {
                _parseErrors.Add($"Line {lineNumber}: Invalid vertex coordinates");
                return;
            }

            _vertices.Add(new Vector4(x, y, z, 1f));
        }

        private void ParseTextureCoord(string[] parts, int lineNumber)
        {
            if (parts.Length < 3)
            {
                _parseErrors.Add($"Line {lineNumber}: Texture coordinate requires at least 2 values, got {parts.Length - 1}");
                return;
            }

            if (!TryParseFloat(parts[1], out float u) ||
                !TryParseFloat(parts[2], out float v))
            {
                _parseErrors.Add($"Line {lineNumber}: Invalid texture coordinates");
                return;
            }

            _textCoords.Add(new Vector2(u, v));
        }

        private void ParseNormal(string[] parts, int lineNumber)
        {
            if (parts.Length < 4)
            {
                _parseErrors.Add($"Line {lineNumber}: Normal requires 3 coordinates, got {parts.Length - 1}");
                return;
            }

            if (!TryParseFloat(parts[1], out float x) ||
                !TryParseFloat(parts[2], out float y) ||
                !TryParseFloat(parts[3], out float z))
            {
                _parseErrors.Add($"Line {lineNumber}: Invalid normal coordinates");
                return;
            }

            _normals.Add(new Vector4(x, y, z, 1f));
        }

        private void ParseFace(string[] parts, int lineNumber)
        {
            if (parts.Length < 4)
            {
                _parseErrors.Add($"Line {lineNumber}: Face requires at least 3 vertices, got {parts.Length - 1}");
                return;
            }

            for (int i = 0; i < parts.Length - 3; i++)
            {
                var indices1 = GetIndicesData(parts[1], lineNumber);
                var indices2 = GetIndicesData(parts[2 + i], lineNumber);
                var indices3 = GetIndicesData(parts[3 + i], lineNumber);

                if (indices1 == null || indices2 == null || indices3 == null)
                    return;

                int[] face = new int[] { indices1.Value.v, indices2.Value.v, indices3.Value.v };
                int[] faceTC = new int[] { indices1.Value.vt, indices2.Value.vt, indices3.Value.vt };
                int[] faceN = new int[] { indices1.Value.vn, indices2.Value.vn, indices3.Value.vn };

                _faces.Add(face);
                _faceTextIndex.Add(faceTC);
                _faceNormalIndex.Add(faceN);
            }
        }

        private (int v, int vt, int vn)? GetIndicesData(string part, int lineNumber)
        {
            string[] indices = part.Split('/');

            if (indices.Length < 3)
            {
                _parseErrors.Add($"Line {lineNumber}: Face index '{part}' must have format v/vt/vn");
                return null;
            }

            if (!int.TryParse(indices[0], out int vIndex))
            {
                _parseErrors.Add($"Line {lineNumber}: Invalid vertex index in '{part}'");
                return null;
            }

            if (!int.TryParse(indices[1], out int tcIndex))
            {
                _parseErrors.Add($"Line {lineNumber}: Invalid texture coordinate index in '{part}'");
                return null;
            }

            if (!int.TryParse(indices[2], out int nIndex))
            {
                _parseErrors.Add($"Line {lineNumber}: Invalid normal index in '{part}'");
                return null;
            }

            // OBJ indices are 1-based, convert to 0-based
            return (vIndex - 1, tcIndex - 1, nIndex - 1);
        }

        private static bool TryParseFloat(string value, out float result)
        {
            return float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        }
    }
}
