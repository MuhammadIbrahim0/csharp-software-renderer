using SoftwareRendering.SharedData;
using System.Numerics;

namespace SoftwareRendering.Starfield
{
    public class _3DStarfield
    {
        private float _spread;
        private float _speed;
        private Vector3[] _positions;
        private float _halfTanAngle = MathF.Tan(((float)(Math.PI / 180.0) * SharedConstants.Fov)/2);

        public _3DStarfield(int numStar, float spread, float speed)
        {
            _spread = spread;
            _speed = speed;
            _positions = new Vector3[numStar];
            InitStars();
        }

        public void StarfieldUpdate(float delta, Bitmap bitmap)
        {
            for (int i = 0; i < _positions.Length; i++)
            {
                UpdateStar(i, delta, bitmap);
            }
        }

        private void InitStars()
        {
            for (int i = 0; i < _positions.Length; i++)
            {
                InitStar(i);
            }
        }

        private void InitStar(int index)
        {
            Random random = new Random();
            float x = (float)((random.NextDouble() - 0.5f) * 2f) * _spread;
            float y = (float)((random.NextDouble() - 0.5f) * 2f) * _spread;
            float z = (float)(random.NextDouble() + 0.00001f) * _spread;
            _positions[index] = new Vector3(x , y, z);
        }

        private void UpdateStar(int index, float delta, Bitmap bitmap)
        {
            float halfHeight = SharedConstants.PictureSizeY / 2.0f;
            float halfWidth = SharedConstants.PictureSizeX / 2.0f;

            _positions[index].Z -= delta * _speed;
            if (_positions[index].Z <= 0) 
            {
                InitStar(index);
            }

            int screenX = (int)(((_positions[index].X / (_positions[index].Z * _halfTanAngle)) * halfWidth) + halfWidth);
            int screenY = (int)(((_positions[index].Y / (_positions[index].Z * _halfTanAngle)) * halfHeight) + halfHeight);

            if (screenX < 0 || screenX >= SharedConstants.PictureSizeX ||
                screenY < 0 || screenY >= SharedConstants.PictureSizeY) 
            {
                InitStar(index);
            }
            else 
            {
                bitmap.SetPixel(screenX, screenY, Color.White);
            }
        }
    }
}
