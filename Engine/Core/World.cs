namespace Engine.Core;

public class World
{
    private readonly List<Actor> actors = [];

    public void SpawnActor(Actor actor)
    {
        actors.Add(actor);
        actor.OnJoinWorld(this);
    }
}
