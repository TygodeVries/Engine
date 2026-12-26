using Engine.Core;
namespace Engine.Behaviours;

public class TestBehaviour : Behaviour
{
    public override void OnAttach()
    {
        Console.WriteLine($"[Test] Behaviour was added to an actor: {Actor}");
    }

    public override void OnJoinWorld()
    {
        Console.WriteLine($"[Test] Behaviour joined the world on actor: {Actor} in world {Actor.World}");
    }
}
