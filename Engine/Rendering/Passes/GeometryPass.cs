using Engine.Rendering.Geo;
using Engine.Rendering.Pipeline;
using OpenTK.Graphics.OpenGL;

namespace Engine.Rendering.Passes
{
    public class GeometryPass : RenderPass
    {
        private RenderTarget target;
        public GeometryPass(RenderTarget target)
        {
            this.target = target;
        }

        public int TotalFaceCount { get; private set; } = 0;
        private List<Geometry> geometries = new();
        public IReadOnlyList<Geometry> GetGeometries()
        {
            return geometries;
        }
        public void AddGeometry(Geometry geometry)
        {
            geometries.Add(geometry);
            TotalFaceCount += geometry.IndexCount;
            Console.WriteLine($"[Geometry Pass] Total Triangle Count: {TotalFaceCount / 3}");
        }

        public void RemoveGeometry(Geometry geometry)
        {
            geometries.Remove(geometry);
            TotalFaceCount -= geometry.IndexCount;
        }

        public List<Uniform> globalUniforms = new();

        /// <summary>
        /// Can only be changed before the render, and might not register if done during.
        /// </summary>
        /// <param name="uniform"></param>
        public void AddGlobalUniform(Uniform uniform)
        {
            globalUniforms.Add(uniform);
        }

        /// <summary>
        /// Can only be changed before the render, and might not register if done during.
        /// </summary>
        /// <param name="uniform"></param>
        public void RemoveGlobalUniform(Uniform uniform)
        {
            globalUniforms.Remove(uniform);
        }

        public override void Render()
        {
            target.Bind(Pipeline.Context.Width, Pipeline.Context.Height);
            GL.Enable(EnableCap.DepthTest);
            GL.ClearColor(0, 0, 0, 0);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            GL.Enable(EnableCap.DepthTest);

            int lastShader = -1;
            int lastVertexArray = -1;
            foreach (var geom in geometries)
            {
                int shaderProgramId = geom.Material.Shader.Id;

                // Swap shaders if needed
                if (shaderProgramId != lastShader)
                {
                    UseShader(shaderProgramId); // Only need to change if we swap shaders
                    lastShader = shaderProgramId;
                }

                // Set all local uniforms
                foreach (Uniform uniform in geom.Uniforms)
                {
                    uniform.Use(shaderProgramId);
                }

                foreach (Uniform uniform in geom.Material.Uniforms)
                {
                    uniform.Use(shaderProgramId);
                }

                // Swap Geometry if needed
                if (geom.VertexArrayId != lastVertexArray)
                {
                    GL.BindVertexArray(geom.VertexArrayId);
                    lastVertexArray = geom.VertexArrayId;
                }

                // Draw
                GL.DrawElements(PrimitiveType.Triangles, geom.IndexCount, DrawElementsType.UnsignedInt, 0);
            }
        }

        private void UseShader(int shaderProgramId)
        {
            GL.UseProgram(shaderProgramId);

            // Reset all global uniforms
            foreach (Uniform uniform in globalUniforms)
            {
                uniform.Use(shaderProgramId);
            }
        }
    }
}
