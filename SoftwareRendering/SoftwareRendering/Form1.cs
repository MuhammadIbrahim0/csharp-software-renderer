using SoftwareRendering.Meshes;
using SoftwareRendering.Scan_Line_Rasterizer;
using SoftwareRendering.SharedData;
using SoftwareRendering.Starfield;
using System.Drawing.Imaging;
using System.Numerics;

namespace SoftwareRendering
{
    public partial class Form1 : Form
    {
        private _3DStarfield _3dStarfield;
        private long _previouisTime;
        private float _delta;
        private float _secondsCounter;
        private float _yRotastion;
        private float _uniformScaleFactor;
        private float _rotationSpeed;
        private Bitmap _texture;
        private Mesh _mesh;
        private Bitmap _frameBuffer;
        private ScanLineRasterizer _scanLineRasterizer;

        private int _pictureSizeX => SharedConstants.PictureSizeX;
        private int _pictureSizeY => SharedConstants.PictureSizeY;
        private int _defaultAlpha => SharedConstants.DefaultAlpha;
        private int _maxARGBValue => SharedConstants.MaxARGBValue;

        public Form1()
        {
            InitializeComponent();
            pictureBox1.ClientSize = new Size(width: _pictureSizeX, height: _pictureSizeY);
            //_3dStarfield = new _3DStarfield(4000, 64f, 15f);
            //_secondsCounter = 0;
            _texture = new Bitmap("Resources\\bricks2.jpg");
            _mesh = new Mesh("Resources\\smoothMonkey2.obj");
            _frameBuffer = new Bitmap(_pictureSizeX, _pictureSizeY, PixelFormat.Format32bppArgb);
            _scanLineRasterizer = new ScanLineRasterizer(_pictureSizeX, _pictureSizeY);
            _yRotastion = 0;
            _uniformScaleFactor = 0.5f;
            _rotationSpeed = 0.01f;
            //scanLineRasterizer.ScanTriangle(new Vertex[] { new Vertex(0,            1,      0, new Vector2(0.5f,   1)),
            //                                               new Vertex(-1,            -1,      0, new Vector2(0,   0)),
            //                                               new Vertex(1,            -1,     0, new Vector2(1,   0))
            //}, _texture, _imgBitmap);
            //scanLineRasterizer.ScanTriangle(new Vertex[] { new Vertex(-0.3f,        1,      0, new Vector2(0,   1)),
            //                                               new Vertex(1,            1,      0, new Vector2(1,   1)),
            //                                               new Vertex(1,            -1,     0, new Vector2(1,   0))
            //}, _texture, _imgBitmap);
            //pictureBox1.Image = (Image)_imgBitmap;

            Application.Idle += HandleApplicationIdle;
        }

        void HandleApplicationIdle(object sender, EventArgs e)
        {
            UpdateApplication();
        }

        public void UpdateApplication()
        {
            UpdateDeltaTime();
            UpdateRender();
            //UpdateStartfield();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void UpdateDeltaTime() 
        {
            long currentTime = GetTicks();
            _delta = (float)((currentTime - _previouisTime) / 10000000.0);
            if (_secondsCounter > 1)
            {
                textBox1.Text = "FPS: " + (1 / (_delta)).ToString();
                _secondsCounter = 0;
            }
            else
            {
                _secondsCounter += _delta;
            }
            _previouisTime = currentTime;
        }

        private void UpdateRender()
        {
            Vector3 scale = new Vector3(1, 1, 1) * _uniformScaleFactor;
            Matrix4x4 transform = Matrix4x4.CreateScale(scale) * Matrix4x4.CreateRotationY(_yRotastion);

            using (var fastTexture = new FastBitmap(_texture, readOnly: true))
            using (var fastBitmap = new FastBitmap(_frameBuffer))
            {
                fastBitmap.Clear(); // Clear to black
                _scanLineRasterizer.ClearZBuffer();
                _scanLineRasterizer.DrawMesh(_mesh, transform, fastTexture, fastBitmap);
            }

            pictureBox1.Image = _frameBuffer;
            _yRotastion += _rotationSpeed;
        }

        private void RenderUpdate() 
        {
            PreRender();
            Render();
            PostRender();
        }

        private void PreRender()
        {
        }

        private void Render() 
        {
            Bitmap _imgBitmap = GetBitmap();
            for (int i = 0; i < _pictureSizeX; i++)
            {
                for (int j = 0; j < _pictureSizeY; j++)
                {
                    _imgBitmap.SetPixel(i, j, Color.FromArgb(
                        alpha : _defaultAlpha,
                        red : (int)(((1.0f * i) / _pictureSizeX) * _maxARGBValue),
                        green : (int)(((1.0f * j) / _pictureSizeY) * _maxARGBValue),
                        blue : (int)((1-((1.0f * (i + j)) / (_pictureSizeX + _pictureSizeY))) * _maxARGBValue)));
                }
            }
            pictureBox1.Image = (Image)_imgBitmap;
        }

        private void PostRender()
        {
        }

        private void UpdateStartfield()
        {
            Bitmap _imgBitmap = GetBitmap();
            _3dStarfield.StarfieldUpdate(_delta, _imgBitmap);
            pictureBox1.Image = (Image)_imgBitmap;
        }

        private long GetTicks()
        {
            return DateTime.Now.Ticks;
        }

        private Bitmap GetBitmap() 
        {
            return new Bitmap(width: _pictureSizeX, height: _pictureSizeY, format: PixelFormat.Format32bppRgb);
            //new Bitmap(width: _pictureSizeX, height: _pictureSizeY, format: PixelFormat.Format32bppArgb);
        }

        private Bitmap GetTexture()
        {
            int height = 10;
            int width = 10;
            Bitmap texture = new Bitmap(width, height, format: PixelFormat.Format32bppArgb);
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if ((x % 2 == 0 && y % 2 != 0) || (x % 2 != 0 && y % 2 == 0))
                    {
                        texture.SetPixel(x, y, Color.Black);
                    }
                    else 
                    {
                        texture.SetPixel(x, y, Color.White);
                    }
                }
            }
            return texture;
        }
    }
}
