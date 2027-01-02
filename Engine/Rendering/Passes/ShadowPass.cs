using Engine.Assets.Shaders;
using Engine.Rendering.Geo;
using Engine.Rendering.Pipeline;
using OpenTK.Graphics.OpenGL;

namespace Engine.Rendering.Passes
{
    public class ShadowPass : RenderPass
    {
        public Uniform LightViewProj => lightViewProj;
        public const int Resolution = 2048;
        public RenderTarget Target { get; } = new();
        private Shader shader;
        private Uniform lightViewProj;
        private GeometryPass geometry;
        public ShadowPass(GeometryPass geometry, Shader shader, Uniform lightViewProj)
        {
            this.shader = shader;
            this.geometry = geometry;
            this.lightViewProj = lightViewProj;
        }

        public override void Setup()
        {
            shader.Compile();
        }

        public override void Render()
        {
            Target.Bind(Resolution, Resolution);
            GL.Viewport(0, 0, Resolution, Resolution);
            GL.Enable(EnableCap.DepthTest);
            GL.Clear(ClearBufferMask.DepthBufferBit);

            GL.UseProgram(shader.Id);
            lightViewProj.Use(shader.Id);

            foreach (Geometry geom in geometry.GetGeometries())
            {
                foreach (Uniform u in geom.Uniforms)
                    u.Use(shader.Id);

                GL.BindVertexArray(geom.VertexArrayId);
                GL.DrawElements(PrimitiveType.Triangles, geom.IndexCount, DrawElementsType.UnsignedInt, 0);
            }

            GL.Viewport(0, 0, Pipeline.Context.Width, Pipeline.Context.Height);
        }
    }
}
