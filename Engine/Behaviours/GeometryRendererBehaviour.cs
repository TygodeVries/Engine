using Engine.Assets.Models;
using Engine.Core;
using Engine.Rendering.Geo;

namespace Engine.Behaviours
{
    public class GeometryRendererBehaviour : Behaviour
    {
        public Geometry Geometry { get; private set; } = new Geometry();

        public void SetModel(Model model)
        {
            Geometry.SetModel(model);
        }
    }
}
