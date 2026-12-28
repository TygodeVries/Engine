namespace Engine.Core;

public class Actor
{

    /// <summary>
    /// The world the actor is in.
    /// Is only set after OnJoinWorld is called.
    /// </summary>
    public World? World { get; private set; }
    private readonly Dictionary<Type, Behaviour> behaviours = [];

    /// <summary>
    /// Add a behaviour of a spesific type to the Actor.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns>The attached instance of the object of type T</returns>
    /// <exception cref="Exception">Throws an exception if this type is already attached to this behaviour.</exception>
    public T AddBehaviour<T>() where T : Behaviour, new()
    {
        /// I am not fully sure about if this is a good design choise.
        /// But it does mean we don't have to deal with things changing after a object is spawned.
        /// This can keep everything predictable. But it might be frustrating to some
        if (World != null)
            throw new Exception("The actor is already spawned in the world. Behaviours can not be added after the actor has been spawned!");

        if (behaviours.ContainsKey(typeof(T)))
        {
            throw new Exception($"Actor already has {typeof(T)} behaviour!");
        }

        T behaviour = new()
        {
            Actor = this
        };

        behaviours.Add(typeof(T), behaviour);

        behaviour.OnAttach();

        return behaviour;
    }

    public T? GetBehaviour<T>() where T : Behaviour, new()
    {
        if (behaviours.TryGetValue(typeof(T), out var value))
        {
            return (T)value;
        }

        return null;
    }

    public void OnLeaveWorld()
    {
        foreach (Behaviour behaviour in behaviours.Values)
        {
            behaviour.OnLeaveWorld();
        }
        World = null;
    }

    public bool CanJoinWorld(World world, out string? error)
    {
        if (world == null)
        {
            error = "The world the actor is trying to join is null.";
            return false;
        }

        if (this.World != null)
        {
            error = "The actor is already in a world.";
            return false;
        }

        error = null;
        return true;
    }

    public void OnJoinWorld(World world)
    {
        if (!CanJoinWorld(world, out string? error))
        {
            throw new Exception(error);
        }


        World = world;
        foreach (Behaviour behaviour in behaviours.Values)
        {
            behaviour.OnJoinWorld();
        }
    }

    public void OnUpdate()
    {
        foreach (Behaviour behaviour in behaviours.Values)
            behaviour.OnUpdate();
    }

    public Transform Transform { get; } = new();
}
