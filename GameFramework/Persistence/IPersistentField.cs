#nullable enable

using GameFramework.Identification;

namespace GameFramework.Persistence
{
    /// <summary>
    /// Single contract for any persisted field automatically discovered by <c>EntityStateSerializer</c>.
    /// Fields are instantiated as field initializers on components (never in Awake/Start for NGO NetworkVariables)
    /// and discovered once per component <see cref="System.Type"/> via cached reflection.
    /// </summary>
    public interface IPersistentField
    {
        /// <summary>
        /// Stable key unique within the owning component, decoupled from the C# field name
        /// so refactoring field names never breaks existing saves.
        /// </summary>
        string SaveKey { get; }

        /// <summary>
        /// Ascending execution order during Pass 1 restore (default 0).
        /// Use when one field depends on another being restored first (e.g. completed missions before active missions).
        /// </summary>
        int RestoreOrder { get; }

        /// <summary>
        /// Captures the current field state as MemoryPack bytes.
        /// Return an empty array to omit this key from the snapshot (e.g. empty lists or unset references).
        /// </summary>
        byte[] CaptureBytes();

        /// <summary>
        /// Restores the field state during Pass 1.
        /// Receives <see cref="System.Array.Empty{T}"/> when the key was absent from the snapshot so
        /// scene-placed actors can reset any stale runtime state back to their defaults.
        /// </summary>
        void RestoreBytes(byte[] data);
    }

    /// <summary>
    /// Optional Pass 2 contract implemented by fields that reference other actors by UUID.
    /// Executed only after every actor in the world has been spawned and had its UUID restored in Pass 1.
    /// </summary>
    public interface IPersistentFieldLinker
    {
        /// <summary>
        /// Resolves deferred actor UUIDs against the world <paramref name="registry"/> and re-establishes links.
        /// </summary>
        void ResolveReferences(IIDRegistry registry);
    }

    /// <summary>
    /// Optional lifecycle hook on a component surrounding the Pass 1 restoration of its fields
    /// (e.g. clearing derived caches or releasing runtime handles before fields are repopulated).
    /// </summary>
    public interface IPersistentLifecycle
    {
        /// <summary>Called once before any <see cref="IPersistentField"/> on this component is restored.</summary>
        void OnBeforeRestore() { }

        /// <summary>Called once after all <see cref="IPersistentField"/>s on this component have been restored.</summary>
        void OnAfterRestore() { }
    }
}
