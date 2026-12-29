using Engine.Mathematics;
using OpenTK.Graphics.OpenGL;


namespace Engine.Rendering.Geo
{
    // #TODO Would be better to use a T generic in the future for GC 
    public unsafe class Uniform
    {
        private Dictionary<int, int> locations = new();
        public int GetLocation(int shaderProgramId)
        {
            if (locations.TryGetValue(shaderProgramId, out int location))
            {
                return location;
            }

            location = GL.GetUniformLocation(shaderProgramId, Field);
            locations[shaderProgramId] = location;
            return location;
        }

        public Uniform(string field, object value)
        {
            this.Field = field;
            this.Value = value;
        }

        public string Field { get; private set; }
        public object Value { get; set; }

        public void Use(int shaderProgramId)
        {
            int location = GetLocation(shaderProgramId);
            if (location == -1)
                return; // Might want to send an error, but since we are introducing global uniforms. that might get annoying.

            switch (Value)
            {
                // Integers
                case int i:
                    GL.Uniform1i(location, i);
                    break;

                case bool b:
                    GL.Uniform1i(location, b ? 1 : 0);
                    break;

                // Floating point
                case float f:
                    GL.Uniform1f(location, f);
                    break;

                case double d:
                    GL.Uniform1d(location, d);
                    break;

                // Vectors
                case Vector2 v2:
                    GL.Uniform2f(location, v2.x, v2.y);
                    break;

                case Vector3 v3:
                    GL.Uniform3f(location, v3.x, v3.y, v3.z);
                    break;
                case Matrix4 m4:
                    var openTkMatrix = m4.ToOpenTk();
                    GL.UniformMatrix4f(location, 1, false, ref openTkMatrix);
                    break;

                // Arrays
                case Vector3[] v3s:

                    float[] data = v3s
                        .SelectMany(v => new[] { v.x, v.y, v.z })
                        .ToArray();

                    fixed (float* ptr = data)
                    {
                        GL.Uniform3fv(location, v3s.Length, ptr);
                    }

                    break;

                default:
                    throw new InvalidCastException(
                        $"{Value?.GetType().FullName ?? "null"} is not a supported type for a uniform."
                    );
            }
        }
    }
}
