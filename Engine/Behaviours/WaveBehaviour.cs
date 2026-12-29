using Engine.Core;
using Engine.Mathematics;

namespace Engine.Behaviours
{

    /// <summary>
    /// Moves the actor's y over Cos(Time)
    /// </summary>
    public class WaveBehaviour : Behaviour
    {
        private float startY = 0;
        public override void OnAttach()
        {
            startY = Actor.Transform.Position.y;
        }

        public override void OnUpdate()
        {
            Actor.Transform.Position.y = MathF.Cos(Time.TotalTime + (Actor.Transform.Position.x / 10) + (Actor.Transform.Position.z / 10)) + startY;
        }
    }
}
