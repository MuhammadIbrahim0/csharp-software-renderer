using SoftwareRendering.Scan_Line_Rasterizer;
using System.Numerics;

namespace SoftwareRendering.Meshes
{
    public class Mesh
    {
        private List<Vertex> _vertices { get; } = new();
        private List<int[]> _faces { get; } = new();

        public Vertex Vertex(int index) => _vertices[index];
        public int[] Face(int index) => _faces[index];
        public int NumberOfFaces => _faces.Count;

        public Mesh(string fileName) 
        {
            Model model = new Model(fileName);
            for (int fi = 0; fi < model.Faces.Count; fi++)
            {
                int[] faceIndices = new int[3];
                for (int v = 0; v < 3; v++)
                {
                    Vector2 textureCoords = model.TextCoords[model.FaceTextIndex[fi][v]];
                    Vector4 normal = model.Normals[model.FaceNormalIndex[fi][v]];
                    _vertices.Add(new Vertex(model.Vertices[model.Faces[fi][v]], textureCoords, normal));
                    faceIndices[v] = fi * 3 + v;
                }
                _faces.Add(faceIndices);
            }
        }
    }
}
