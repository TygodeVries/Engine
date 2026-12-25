using System.Runtime.InteropServices;

namespace Engine.Mathematics
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Vector3
    {
        public float x;
        public float y;
        public float z;

        public Vector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static Vector3 Zero => new Vector3(0, 0, 0);

        public static Vector3[] FromSimple(float[] floats)
        {
            if (floats == null)
            {
                throw new ArgumentNullException(nameof(floats));
            }

            if (floats.Length % 3 != 0)
            {
                throw new ArgumentException("Input float array length must be a multiple of 3.", nameof(floats));
            }

            int vectorCount = floats.Length / 3;
            Vector3[] result = new Vector3[vectorCount];

            for (int i = 0; i < vectorCount; i++)
            {
                int baseIndex = i * 3;
                result[i] = new Vector3(
                    floats[baseIndex],
                    floats[baseIndex + 1],
                    floats[baseIndex + 2]
                );
            }

            return result;
        }

        public static float[] ToSimple(Vector3[] vectors)
        {
            if (vectors == null)
            {
                throw new ArgumentNullException(nameof(vectors));
            }

            float[] result = new float[vectors.Length * 3];

            for (int i = 0; i < vectors.Length; i++)
            {
                int baseIndex = i * 3;
                result[baseIndex] = vectors[i].x;
                result[baseIndex + 1] = vectors[i].y;
                result[baseIndex + 2] = vectors[i].z;
            }

            return result;
        }

        public OpenTK.Mathematics.Vector3 ToOpenTK()
        {
            return new OpenTK.Mathematics.Vector3(x, y, z);
        }
    }
}
