using Engine.Assets.Shaders;
using Engine.Rendering.Geo;
using Engine.Rendering.Pipeline;
using OpenTK.Graphics.OpenGL;

namespace Engine.Rendering.Passes
{
    public class LightPass : RenderPass
    {
        private int vao;
        private RenderTarget gBuffer;
        private Shader shader;

        // Information like lighting
        public List<Uniform> Uniforms { get; } = new();

        public RenderTarget? ShadowMap { get; set; }

        public LightPass(RenderTarget gBuffer, Shader shader)
        {
            this.gBuffer = gBuffer;
            this.shader = shader;
        }

        public override void Setup()
        {
            vao = GL.GenVertexArray();
            shader.Compile();

            Uniforms.Add(new Uniform("uAlbedo", 0));
            Uniforms.Add(new Uniform("uNormal", 1));
            Uniforms.Add(new Uniform("uDepth", 2));
        }

        public override void Render()
        {
            // Main window
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);

            GL.Disable(EnableCap.DepthTest);
            GL.UseProgram(shader.Id);

            BindTexture(TextureUnit.Texture0, gBuffer.Color[0]);
            BindTexture(TextureUnit.Texture1, gBuffer.Color[1]);
            BindTexture(TextureUnit.Texture2, gBuffer.Depth);

            if (ShadowMap != null)
                BindTexture(TextureUnit.Texture3, ShadowMap.Depth);

            foreach (Uniform uniform in Uniforms)
                uniform.Use(shader.Id);

            GL.BindVertexArray(vao);
            GL.DrawArrays(PrimitiveType.Triangles, 0, 3);
        }

        private void BindTexture(TextureUnit unit, int texture)
        {
            GL.ActiveTexture(unit);
            GL.BindTexture(TextureTarget.Texture2D, texture);
        }
    }
}
