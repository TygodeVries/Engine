namespace Engine.Core;

public abstract class Behaviour
{


    /// <summary>
    /// The Actor this behaviour is attached to.
    /// </summary>
    /// <remarks>
    /// This property is only available after the behaviour's constructor has completed.
    /// </remarks>
    public Actor Actor { get; set; } = null!;

    /// <summary>
    /// A shortcut for Actor.Transform
    /// </summary>
    public Transform Transform => Actor.Transform;

    /// <summary>
    /// Called when this behaviour is attached to an Actor.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the first lifecycle method invoked when the behaviour is added.
    /// </para>
    /// <para>
    /// The Actor is not guaranteed to be part of a world yet.
    /// See <see cref="Engine.Actor"/> and <see cref="Actor.AddComponent{T}()"/>
    /// for more information.
    /// </para>
    /// </remarks>
    /// <seealso cref="OnDetach"/>
    public virtual void OnAttach() { }

    /// <summary>
    /// Called when the actor this behaviour is attached to joins a world.
    /// </summary>
    /// <remarks>
    /// <para>
    /// An actor can only be part of one world at a time.
    /// </para>
    /// </remarks>
    public virtual void OnJoinWorld() { }

    /// <summary>
    /// Called when the actor this behaviour is attached to leaves a world.
    /// </summary>
    /// <remarks>
    /// <para>
    /// An actor can only be part of one world at a time.
    /// </para>
    /// <para>
    /// The World variable is still accessabile, until after this function finishes.
    /// </para>
    /// </remarks>
    public virtual void OnLeaveWorld() { }


    /// <summary>
    /// Called at the start of every frame.
    /// </summary>
    public virtual void OnUpdate() { }
}
