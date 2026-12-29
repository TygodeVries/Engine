using Engine.Core;
using Engine.Mathematics;
using Engine.Rendering;
using Engine.Rendering.Geo;
using Engine.Rendering.Passes;
using OpenTK.Graphics.OpenGL;

namespace Engine.Behaviours
{
    public class CameraBehaviour : Behaviour
    {
        private readonly RenderTarget target = new(InternalFormat.Rgba8, InternalFormat.Rgba16f);
        private readonly GeometryPass geometryPass;

        private Uniform projectionMatrix;
        private Uniform viewMatrix;

        public GeometryPass GetGeometryPass()
        {
            return geometryPass;
        }

        public RenderTarget Target => target;

        public CameraBehaviour()
        {
            geometryPass = new GeometryPass(target);
            projectionMatrix = new Uniform("uProjection", Matrix4.Identity);
            viewMatrix = new Uniform("uView", Matrix4.Identity);

            geometryPass.AddGlobalUniform(projectionMatrix);
            geometryPass.AddGlobalUniform(viewMatrix);
        }

        public override void OnUpdate()
        {
            // #FIX Does not need to be updated every frame
            var context = geometryPass.Pipeline.Context;
            float aspect = Math.Max(context.Width, 1) / (float)Math.Max(context.Height, 1);
            projectionMatrix.Value = Matrix4.CreatePerspectiveFieldOfView(90, aspect, 0.1f, 1000f);

            var t = Actor.Transform;
            viewMatrix.Value = (Matrix4.CreateRotationXYZ(t.Rotation) *
                                Matrix4.CreateTranslation(t.Position)).Inverted();
        }

        public Matrix4 GetViewMatrix()
        {
            return (Matrix4)viewMatrix.Value;
        }

        public Matrix4 GetProjectionMatrix()
        {
            return (Matrix4)projectionMatrix.Value;
        }

        public override void OnJoinWorld()
        {
            if (geometryPass.Pipeline == null)
                throw new Exception("The geometrypass on the camera behavouir was not registered with the render pipeline before the actor was spawned in the world");

            foreach (Actor actor in Actor.World!.GetActors())
            {
                if (actor != Actor) // Otherwise we get registered twice.
                    RegisterActor(actor);
            }

            Actor.World!.OnActorJoin += RegisterActor;
            Actor.World!.OnActorLeave += UnregisterActor;
        }

        public override void OnLeaveWorld()
        {
            Actor.World!.OnActorJoin -= RegisterActor;
            Actor.World!.OnActorLeave -= UnregisterActor;

            foreach (Actor actor in Actor.World!.GetActors())
            {
                if (actor != Actor) // Otherwise we get deregistered twice.
                    UnregisterActor(actor);
            }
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
