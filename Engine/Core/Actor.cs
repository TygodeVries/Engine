namespace Engine.Core;

public class Actor
{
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

    public void OnJoinWorld(World world)
    {
        if (this.World != null)
        {
            throw new Exception("Actor is already part of a world!");
        }

        World = world;
        foreach (Behaviour behaviour in behaviours.Values)
        {
            behaviour.OnJoinWorld();
        }
    }
}
