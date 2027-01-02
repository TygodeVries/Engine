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
        public Material Material { get; private set; } = new(Shader.GetFallback());
        public List<Uniform> Uniforms { get; private set; } = new();

        public void SetModel(Model model)
        {
            this.model = model;

            if (!model.Uploaded)
                model.Upload();
        }

        public void SetMaterial(Material material)
        {
            if (!material.Shader.IsCompiled)
                material.Shader.Compile();

            this.Material = material;
        }
    }
}
