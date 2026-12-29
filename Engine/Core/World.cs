namespace Engine.Core;

public class World
{
    private readonly List<Actor> actors = [];

    public void JoinActor(Actor actor)
    {
        if (!actor.CanJoinWorld(this, out string? error))
        {
            throw new Exception(error);
        }

        actors.Add(actor);
        actor.OnJoinWorld(this);

        OnActorJoin?.Invoke(actor);
    }

    public void LeaveActor(Actor actor)
    {
        if (actor.World != this)
            throw new Exception("The actor tried to leave a world it is not in!");

        OnActorLeave?.Invoke(actor);
        actor.OnLeaveWorld();
        actors.Remove(actor);
    }

    public IReadOnlyList<Actor> GetActors()
    {
        return actors;
    }

    public void Update()
    {
        foreach (Actor actor in actors.ToArray()) // Create a copy
        {
            if (actor.World != this) continue;
            actor.OnUpdate();
        }
    }
    /// <summary>
    /// Called AFTER a actor joins a world.
    /// </summary>
    public event Action<Actor>? OnActorJoin;

    /// <summary>
    /// Called BEFORE a actor leaves a world.
    /// </summary>
    public event Action<Actor>? OnActorLeave;
}
