using System.Numerics;

namespace SoftwareRendering.SharedData
{
    public class SharedConstants
    {
        // Display settings
        public const int PictureSizeX = 720;
        public const int PictureSizeY = 720;
        public const int DefaultAlpha = 255;
        public const int MaxARGBValue = 255;
        public const float Fov = 90.0f;

        // Lighting settings
        public static readonly Vector4 LightDirection = Vector4.Normalize(new Vector4(2, 2, -1, 0));
        public const float DiffuseCoefficient = 0.9f;
        public const float AmbientCoefficient = 0.1f;
    }
}
