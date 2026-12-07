#nullable enable

using GameFramework.Identification;

namespace GameFramework.Dependencies
{
    /// <summary>
    /// Optional second pass executed on the server after every entity in a snapshot has been
    /// spawned and deserialized.
    ///
    /// <para>Components that store cross-entity references as UUID strings during
    /// <see cref="ISerializedObject.Deserialize(byte[], ushort)"/> should resolve them here via
    /// <paramref name="registry"/> and re-apply gameplay relations (pickup, socket insert, seat occupancy, etc.)
    /// through the regular server gameplay API. Unresolved UUIDs must degrade gracefully.</para>
    /// </summary>
    public interface ISerializedObjectLinker
    {
        /// <summary>
        /// Resolves deferred cross-entity UUID references once all snapshot entities exist.
        /// </summary>
        /// <param name="registry">Lookup mapping persisted UUID strings to live entities/actors.</param>
        void ResolveReferences(IIDRegistry registry);
    }
}
