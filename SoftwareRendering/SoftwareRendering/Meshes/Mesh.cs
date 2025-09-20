using SoftwareRendering.Scan_Line_Rasterizer;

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

            for (int i = 0; i < model.Vertices.Count; i++) 
            {
                _vertices.Add(new Vertex(model.Vertices[i], model.TextCoords[i]));
            }

            _faces = model.Faces;
        }
    }
}
