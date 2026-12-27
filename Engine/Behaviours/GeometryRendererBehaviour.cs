using Engine.Assets.Models;
using Engine.Assets.Shaders;
using Engine.Core;
using Engine.Mathematics;
using Engine.Rendering.Geo;

namespace Engine.Behaviours
{
    public class GeometryRendererBehaviour : Behaviour
    {
        public Geometry Geometry { get; private set; } = new Geometry();

        // Uniforms
        private Uniform modelUniform = new Uniform("uModel", Matrix4.Identity);

        public void SetModel(Model model)
        {
            Geometry.SetModel(model);
        }


        /// <summary>
        /// Notice: This function will be replaced by the Materials API soon.
        /// </summary>
        /// <param name="shader"></param>
        public void SetShader(Shader shader)
        {
            Geometry.SetShader(shader);
        }

        public override void OnAttach()
        {
            Geometry.Uniforms.Add(modelUniform);
        }

        public override void OnUpdate()
        {
            modelUniform.Value = Actor.Transform.Matrix;
        }
    }
}
