using SoftwareRendering.Scan_Line_Rasterizer;
using System.Numerics;

namespace SoftwareRendering.Transform
{
    public static class TransformHelper
    {
        public static Matrix4x4 InitScreenSpaceTransform(float halfWidth, float halfHeight)
        {
            return new Matrix4x4(m11: halfWidth, m12: 0,           m13: 0,     m14: halfWidth - 0.5f,
                                 m21: 0,         m22: -halfHeight,  m23: 0,     m24: halfHeight - 0.5f,
                                 m31: 0,         m32: 0,           m33: 1,     m34: 0,
                                 m41: 0,         m42: 0,           m43: 0,     m44: 1);
        }

        public static Vector4 Transform(Vector4 vector,  Matrix4x4 transform)
        {
            return new Vector4(
                vector.X * transform.M11 + vector.Y * transform.M12 + vector.Z * transform.M13 + vector.W * transform.M14,
                vector.X * transform.M21 + vector.Y * transform.M22 + vector.Z * transform.M23 + vector.W * transform.M24,
                vector.X * transform.M31 + vector.Y * transform.M32 + vector.Z * transform.M33 + vector.W * transform.M34,
                vector.X * transform.M41 + vector.Y * transform.M42 + vector.Z * transform.M43 + vector.W * transform.M44
                );
        }

        public static Vector4 PerspectiveDivide(Vector4 vector)
        {
            return new Vector4(vector.X / vector.W, vector.Y / vector.W, vector.Z / vector.W, vector.W);
        }
    }
}
