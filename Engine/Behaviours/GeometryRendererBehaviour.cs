using Engine.Assets.Models;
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

        public void SetMaterial(Material material)
        {
            Geometry.SetMaterial(material);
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
