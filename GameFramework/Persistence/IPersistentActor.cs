#nullable enable

namespace GameFramework.Persistence
{
    /// <summary>
    /// Contract for an actor that participates in world persistence (snapshot capture, restore, and reference linking).
    /// </summary>
    public interface IPersistentActor : IActor
    {
        /// <summary>
        /// Whether this actor should be captured and restored by world persistence.
        /// </summary>
        bool IsPersistent { get; }
    }
}
