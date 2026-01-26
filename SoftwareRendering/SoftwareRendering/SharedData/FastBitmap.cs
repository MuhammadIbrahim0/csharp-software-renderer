using System.Drawing.Imaging;

namespace SoftwareRendering.SharedData
{
    public unsafe class FastBitmap : IDisposable
    {
        private readonly Bitmap _bitmap;
        private BitmapData? _bitmapData;
        private byte* _scan0;
        private int _stride;
        private readonly int _width;
        private readonly int _height;
        private readonly bool _isReadOnly;

        public int Width => _width;
        public int Height => _height;

        public FastBitmap(Bitmap bitmap, bool readOnly = false)
        {
            _bitmap = bitmap;
            _width = bitmap.Width;
            _height = bitmap.Height;
            _isReadOnly = readOnly;
            Lock();
        }

        private void Lock()
        {
            var lockMode = _isReadOnly ? ImageLockMode.ReadOnly : ImageLockMode.ReadWrite;
            _bitmapData = _bitmap.LockBits(
                new Rectangle(0, 0, _width, _height),
                lockMode,
                PixelFormat.Format32bppArgb);
            _scan0 = (byte*)_bitmapData.Scan0;
            _stride = _bitmapData.Stride;
        }

        public void SetPixel(int x, int y, Color color)
        {
            byte* pixel = _scan0 + (y * _stride) + (x * 4);
            pixel[0] = color.B;
            pixel[1] = color.G;
            pixel[2] = color.R;
            pixel[3] = color.A;
        }

        public void SetPixel(int x, int y, byte r, byte g, byte b, byte a = 255)
        {
            byte* pixel = _scan0 + (y * _stride) + (x * 4);
            pixel[0] = b;
            pixel[1] = g;
            pixel[2] = r;
            pixel[3] = a;
        }

        public Color GetPixel(int x, int y)
        {
            byte* pixel = _scan0 + (y * _stride) + (x * 4);
            return Color.FromArgb(pixel[3], pixel[2], pixel[1], pixel[0]);
        }

        public void GetPixel(int x, int y, out byte r, out byte g, out byte b, out byte a)
        {
            byte* pixel = _scan0 + (y * _stride) + (x * 4);
            b = pixel[0];
            g = pixel[1];
            r = pixel[2];
            a = pixel[3];
        }

        public void Clear(byte r = 0, byte g = 0, byte b = 0, byte a = 255)
        {
            // Create a 4-byte pattern for the clear color (BGRA)
            uint clearColor = (uint)(b | (g << 8) | (r << 16) | (a << 24));

            for (int y = 0; y < _height; y++)
            {
                uint* row = (uint*)(_scan0 + y * _stride);
                for (int x = 0; x < _width; x++)
                {
                    row[x] = clearColor;
                }
            }
        }

        public void Dispose()
        {
            if (_bitmapData != null)
            {
                _bitmap.UnlockBits(_bitmapData);
                _bitmapData = null;
            }
        }
    }
}
