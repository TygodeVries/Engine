using Engine.Core;
using Engine.Mathematics;
using Runtime.Input;

namespace Engine.Behaviours
{
    public class FlightBehaviour : Behaviour
    {
        public override void OnUpdate()
        {
            if (Keyboard.Current.IsPressed(Key.W))
            {
                Transform.Position.z -= Time.DeltaTime * 5;
            }

            if (Keyboard.Current.IsPressed(Key.S))
            {
                Transform.Position.z += Time.DeltaTime * 5;
            }

            if (Keyboard.Current.IsPressed(Key.D))
            {
                Transform.Position.x += Time.DeltaTime * 5;
            }

            if (Keyboard.Current.IsPressed(Key.A))
            {
                Transform.Position.x -= Time.DeltaTime * 5;
            }

            if (Keyboard.Current.IsPressed(Key.Space))
            {
                Transform.Position.y += Time.DeltaTime * 5;
            }

            if (Keyboard.Current.IsPressed(Key.LeftShift))
            {
                Transform.Position.y -= Time.DeltaTime * 5;
            }
        }
    }
}
