using System.Runtime.InteropServices;

namespace Engine.Mathematics
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Vector2
    {
        public float x;
        public float y;

        public Vector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public static Vector2 Zero => new Vector2(0, 0);

        public static Vector2[] FromSimple(float[] floats)
        {
            if (floats == null)
            {
                throw new ArgumentNullException(nameof(floats));
            }

            if (floats.Length % 2 != 0)
            {
                throw new ArgumentException("Input float array length must be a multiple of 2.", nameof(floats));
            }

            int vectorCount = floats.Length / 2;
            Vector2[] result = new Vector2[vectorCount];

            for (int i = 0; i < vectorCount; i++)
            {
                int baseIndex = i * 2;
                result[i] = new Vector2(
                    floats[baseIndex],
                    floats[baseIndex + 1]
                );
            }

            return result;
        }

        public static float[] ToSimple(Vector2[] vectors)
        {
            if (vectors == null)
            {
                throw new ArgumentNullException(nameof(vectors));
            }

            float[] result = new float[vectors.Length * 2];

            for (int i = 0; i < vectors.Length; i++)
            {
                int baseIndex = i * 2;
                result[baseIndex] = vectors[i].x;
                result[baseIndex + 1] = vectors[i].y;
            }

            return result;
        }
    }
}
