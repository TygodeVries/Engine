using Engine.Core;
using Engine.Rendering.Passes;

namespace Engine.Behaviours
{
    public class CameraBehaviour : Behaviour
    {

        // The pass for this camera
        private GeometryPass? geometryPass = null;


        public override void OnJoinWorld()
        {

            foreach (Actor actor in Actor.World!.GetActors())
            {
                RegisterActor(actor);
            }

            Actor.World!.OnActorJoin += RegisterActor;
            Actor.World!.OnActorLeave += UnregisterActor;
        }

        public override void OnLeaveWorld()
        {
            Actor.World!.OnActorJoin -= RegisterActor;
            Actor.World!.OnActorLeave -= UnregisterActor;
        }

        private void RegisterActor(Actor actor)
        {
            GeometryRendererBehaviour? geometryRenderer = actor.GetBehaviour<GeometryRendererBehaviour>();
            if (geometryRenderer == null)
                return; // Has no geometry renderer

            geometryPass!.AddGeometry(geometryRenderer.Geometry);
        }

        private void UnregisterActor(Actor actor)
        {
            GeometryRendererBehaviour? geometryRenderer = actor.GetBehaviour<GeometryRendererBehaviour>();
            if (geometryRenderer == null)
                return; // Has no geometry renderer

            geometryPass!.RemoveGeometry(geometryRenderer.Geometry);
        }
    }
}
