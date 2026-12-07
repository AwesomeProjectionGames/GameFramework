using System;
using System.Collections.Generic;
using GameFramework.Identification;

namespace GameFramework
{
    /// <summary>
    /// Represents state of the game that clients need to know.
    /// Scope / Persistence: Level-specific, replicated to clients.
    /// Key Responsibilities:
    /// - Holds all actors, including PlayerControllers.
    /// - Track player scores, match time, number of players.
    /// - Replicate game rules or state from server to clients.
    /// - Acts as a read-only interface for clients to query game state.
    /// </summary>
    public interface IGameState : IIDRegistry
    {
        IEnumerable<IController> Controllers { get; }
        IEnumerable<IActor> Actors { get; }
        IReadOnlyDictionary<string, IActor> ActorsById { get; }
        /// <summary>
        /// True while a world savegame restore is actively replicating state from the server.
        /// Components can check this on clients to snap visuals/audio silently instead of playing live transitions.
        /// </summary>
        bool IsRestoring { get; }
        event Action OnControllersChanged;
        event Action OnActorsChanged;

        void RegisterActor(IActor actor);
        void UnregisterActor(IActor actor);
        void UpdateActorUuid(IActor actor, string newUuid);
        void FlushNotifications();
    }
}