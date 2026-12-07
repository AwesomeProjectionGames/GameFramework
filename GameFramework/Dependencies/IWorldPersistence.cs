#nullable enable

using System.Threading.Tasks;

namespace GameFramework.Dependencies
{
    /// <summary>
    /// Host-authoritative world persistence service, typically attached to the GameMode entity
    /// and injectable via <c>[BindEntityComponent(false)]</c>.
    /// </summary>
    public interface IWorldPersistence
    {
        /// <summary>
        /// True when the local instance has authority to capture/restore saves and no restore is in progress.
        /// </summary>
        bool CanSave { get; }

        /// <summary>
        /// True while a world restore coroutine is actively running.
        /// </summary>
        bool IsRestoring { get; }

        /// <summary>
        /// Captures the full authoritative world state into a binary snapshot buffer (header + payload).
        /// </summary>
        byte[] CaptureWorldBytes();

        /// <summary>
        /// Begins restoring the world from a binary snapshot buffer produced by <see cref="CaptureWorldBytes"/>.
        /// </summary>
        void RestoreWorldBytes(byte[] snapshotBytes);

        /// <summary>
        /// Captures the world state and atomically writes it to the named save slot on disk.
        /// </summary>
        Task<bool> SaveToSlotAsync(string slotName);

        /// <summary>
        /// Reads the named save slot from disk and begins restoring the world.
        /// </summary>
        bool LoadFromSlot(string slotName);
    }
}
