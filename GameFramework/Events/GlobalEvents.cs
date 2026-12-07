namespace GameFramework.Events
{
    /// <summary>
    /// Events on global event bus should inherit from this class.
    /// Should be used for big events that are relevant to many systems (like player death, level completion, player or controller spawning, etc).
    /// </summary>
    public abstract class GlobalEvents
    {
        
    }
    
    /// <summary>
    /// Fired when the list of controllers in the game state changes (e.g., a new player joins, a player leaves, or a controller is destroyed).
    /// </summary>
    public sealed class OnControllersListChanges : GlobalEvents { }

    /// <summary>
    /// Fired when the list of actors in the game state changes (e.g., a new actor is spawned, an actor is destroyed, or an actor's state changes in a way that affects its presence in the list).
    /// </summary>
    public sealed class OnActorsListChanges : GlobalEvents { }

    /// <summary>
    /// Fired on the server when a world snapshot restore begins.
    /// Systems can pause gameplay input, AI, or timers until <see cref="OnWorldRestoredEvent"/> fires.
    /// </summary>
    public sealed class OnWorldRestoreStartedEvent : GlobalEvents { }

    /// <summary>
    /// Fired on the server once a world snapshot restore (including Pass 2 reference linking) has completed.
    /// </summary>
    public sealed class OnWorldRestoredEvent : GlobalEvents
    {
        public bool Succeeded { get; }
        public OnWorldRestoredEvent(bool succeeded = true) => Succeeded = succeeded;
    }

    /// <summary>
    /// Fired on the server when a player controller has been created and assigned its <see cref="PlayerKey"/>.
    /// Listeners (such as world persistence) can consume the default pawn spawn by calling <see cref="MarkSpawnHandled"/>.
    /// </summary>
    public sealed class OnPlayerControllerCreatedEvent : GlobalEvents
    {
        public IController Controller { get; }
        public string PlayerKey { get; }
        public bool SpawnHandled { get; private set; }

        public OnPlayerControllerCreatedEvent(IController controller, string playerKey)
        {
            Controller = controller;
            PlayerKey = playerKey;
        }

        public void MarkSpawnHandled() => SpawnHandled = true;
    }

    /// <summary>
    /// Fired on the server immediately before a disconnecting player's controller unpossesses and despawns its primary body.
    /// Listeners (such as world persistence) can capture the player's state before cleanup.
    /// </summary>
    public sealed class OnPlayerDisconnectingEvent : GlobalEvents
    {
        public IController Controller { get; }

        public OnPlayerDisconnectingEvent(IController controller)
        {
            Controller = controller;
        }
    }
}