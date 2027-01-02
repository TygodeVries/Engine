using OpenTK.Graphics.OpenGL;

namespace Engine.Assets.Shaders
{
    public class Shader
    {
        public int Id { get; private set; } = -1;
        public string VertexShader { get; private set; }
        public string FragmentShader { get; private set; }

        public bool IsCompiled { get; private set; } = false;

        public Shader(string vertexShader, string fragmentShader)
        {
            this.VertexShader = vertexShader;
            this.FragmentShader = fragmentShader;
        }

        public void Compile()
        {
            if (IsCompiled)
                return;

            int vs = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(vs, VertexShader);
            GL.CompileShader(vs);

            GL.GetShaderi(vs, ShaderParameterName.CompileStatus, out int vStatus);
            if (vStatus == 0)
            {
                GL.GetShaderInfoLog(vs, out string vLog);
                throw new Exception($"Vertex shader failed to compile! Compilation error:\n{vLog}");
            }

            int fs = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(fs, FragmentShader);
            GL.CompileShader(fs);

            GL.GetShaderi(fs, ShaderParameterName.CompileStatus, out int fStatus);
            if (fStatus == 0)
            {
                GL.GetShaderInfoLog(fs, out string fLog);
                throw new Exception($"Fragment shader failed to compile! Compilation error:\n{fLog}");
            }

            int program = GL.CreateProgram();
            GL.AttachShader(program, vs);
            GL.AttachShader(program, fs);
            GL.LinkProgram(program);

            GL.GetProgrami(program, ProgramProperty.LinkStatus, out int programStatus);
            if (programStatus == 0)
            {
                GL.GetProgramInfoLog(program, out string pLog);
                throw new Exception($"Failed to link the fragment and vertex shader! Program link error:\n{pLog}");
            }

            GL.DeleteShader(vs);
            GL.DeleteShader(fs);

            Id = program;

            IsCompiled = true;
        }

        private static Shader? fallback;

        public static Shader GetFallback()
        {
            if (fallback == null)
                fallback = new Shader(
                    // Vertex
                    "#version 330 core\n" +
                    "layout(location = 0) in vec3 aPosition;\n" +
                    "void main() {\n" +
                    "    gl_Position = vec4(aPosition, 1.0);\n" +
                    "}",
                    // Fragment
                    "#version 330 core\n" +
                    "out vec4 FragColor;\n" +
                    "void main() {\n" +
                    "    FragColor = vec4(1.0, 0.0, 1.0, 1.0);\n" +
                    "}"
                );

            return fallback;
        }
    }
}
