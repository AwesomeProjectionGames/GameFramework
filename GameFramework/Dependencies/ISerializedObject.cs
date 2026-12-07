#nullable enable

namespace GameFramework.Dependencies
{
    /// <summary>
    /// Contract for objects that can serialize and deserialize their state as binary bytes.
    /// Used for persistence, savegames, and full state network snapshots.
    ///
    /// <para><b>Responsibility:</b> An <see cref="ISerializedObject"/> placed on an entity is responsible
    /// solely for its own component's state on that entity — never for sibling components or other entities.
    /// The owning actor acts as the root <see cref="ISerializedObject"/> for its entity, aggregating every
    /// sibling <see cref="ISerializedObject"/> from its <see cref="IComponentsContainer"/> (excluding itself).</para>
    ///
    /// <para><b>Server / Late-Join Contract:</b> <see cref="Deserialize(byte[], ushort)"/> runs on the server only
    /// and must write into replicated state (e.g., NetworkVariable / NetworkList) so both connected clients
    /// and late joiners stay synchronized automatically.</para>
    ///
    /// <para><b>Cross-Entity References:</b> Store references to other entities as UUID strings and resolve them
    /// in <see cref="ISerializedObjectLinker.ResolveReferences"/>.</para>
    /// </summary>
    public interface ISerializedObject
    {
        /// <summary>
        /// Schema version for this component's binary payload.
        /// Bump whenever the binary layout changes in a non-tolerant way (e.g., unmanaged structs).
        /// </summary>
        ushort SerializationVersion => 0;

        /// <summary>
        /// Computes the serialized state as raw bytes.
        /// </summary>
        byte[] Serialize();

        /// <summary>
        /// Applies serialized state from raw bytes using the current schema version.
        /// </summary>
        void Deserialize(byte[] data);

        /// <summary>
        /// Applies serialized state produced by <paramref name="version"/>.
        /// Override this method to migrate older binary payloads.
        /// </summary>
        void Deserialize(byte[] data, ushort version) => Deserialize(data);
    }
}
