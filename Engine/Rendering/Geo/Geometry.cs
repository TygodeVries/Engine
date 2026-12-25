using Engine.Assets.Models;
using Engine.Assets.Shaders;

namespace Engine.Rendering.Geo
{
    public class Geometry
    {
        /* Mesh Data */
        private Model? model;
        public int VertexArrayId => model?.Id ?? -1;
        public int IndexCount => model?.Index.Length ?? 0;

        /* Shader Data */
        public int ShaderProgramId { get; private set; }
        public List<Uniform> Uniforms { get; private set; } = new();

        public void SetModel(Model model)
        {
            this.model = model;

            if (!model.Uploaded)
                model.Upload();
        }

        public void SetShader(Shader shader)
        {
            if (!shader.IsCompiled)
                shader.Compile();

            ShaderProgramId = shader.Id;
        }
    }
}
