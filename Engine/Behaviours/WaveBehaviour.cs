using Engine.Core;
using Engine.Mathematics;

namespace Engine.Behaviours
{

    /// <summary>
    /// Moves the actor's y over Cos(Time)
    /// </summary>
    public class WaveBehaviour : Behaviour
    {
        public override void OnUpdate()
        {
            Actor.Transform.Position.y = MathF.Cos(Time.TotalTime);
        }
    }
}
