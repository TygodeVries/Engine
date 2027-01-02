using Engine.Assets.Shaders;

namespace Engine.Rendering.Geo
{
    public class Material
    {
        public Shader Shader { get; private set; }
        public Material(Shader shader)
        {
            this.Shader = shader;
        }

        public List<Uniform> Uniforms = new();

        public void SetTexture(string field, Texture texture)
        {
            foreach (var uniform in Uniforms)
            {
                if (uniform.Field == field)
                {
                    uniform.Value = texture;
                    return;
                }
            }

            Uniforms.Add(new Uniform(field, texture));
        }
    }
}
