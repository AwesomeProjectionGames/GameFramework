#nullable enable

using UnityEngine;

namespace GameFramework
{
    /// <summary>
    /// Represents a non-physical entity that can control a pawn. A controller can 
    /// possess or unpossess a pawn to direct its behavior.
    /// </summary>
    public interface IController : IActor
    {
        /// <summary>
        /// The machine owning this controller.
        /// </summary>
        IMachine Machine { get; }
        
        /// <summary>
        /// Gets the display name of this controller / the name of the 'AI' or the real person controlling it.
        /// </summary>
        string Name { get; }
        
        /// <summary>
        /// Gets or sets the pawn currently controlled by this controller.
        /// </summary>
        IActor? ControlledActor { get; set; }
        
        /// <summary>
        /// Ourselves as an IController
        /// </summary>
        IController? IActor.Controller => this;
        
        /// <summary>
        /// Get a spectate controller for managing spectating behavior (UIs, cameras, etc).
        /// Generally, this will be the SpectateController for every player controller (if split screen) or a full screen SpectateController.
        /// </summary>
        ISpectateController? SpectateController { get; set; }

        /// <summary>
        /// Stable persistent player identifier (independent of ephemeral network ClientId), used as key in savegames.
        /// </summary>
        string PlayerKey { get; }

        /// <summary>
        /// The primary physical body (pawn) associated with this controller for persistence and respawn tracking.
        /// It's like the default pawn spawned with the controller. It should be the only Pawn that should disapear when the player disconnect.
        /// </summary>
        IPawn? PrimaryBody { get; }

        /// <summary>
        /// Assigns the persistent <see cref="PlayerKey"/> for this controller (server-authoritative).
        /// </summary>
        void SetPlayerKey(string playerKey);

        /// <summary>
        /// Sets the primary physical body associated with this controller.
        /// </summary>
        void SetPrimaryBody(IPawn? body);

        /// <summary>
        /// Possesses the specified actor, transferring control to this controller.
        /// </summary>
        /// <param name="actor">The actor to possess.</param>
        /// <exception cref="System.ArgumentNullException">Thrown if the pawn is null.</exception>
        /// <exception cref="System.InvalidOperationException">Thrown if the controller is already possessing a pawn.</exception>
        void PossessActor(IActor actor);

        /// <summary>
        /// Unpossesses the currently controlled actor.
        /// </summary>
        /// <exception cref="System.InvalidOperationException">Thrown if the controller is not possessing any actor.</exception>
        void UnpossessActor();
    }
}