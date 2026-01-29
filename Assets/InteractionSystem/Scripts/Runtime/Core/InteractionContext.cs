using UnityEngine;
using InteractionSystem.Runtime.Player;

namespace InteractionSystem.Runtime.Core
{
    /// <summary>
    /// Carries context data for an interaction attempt.
    /// </summary>
    public readonly struct InteractionContext
    {
        #region Properties

        /// <summary>
        /// The interactor GameObject (usually the player).
        /// </summary>
        public GameObject Interactor { get; }

        /// <summary>
        /// The inventory associated with the interactor.
        /// </summary>
        public Inventory Inventory { get; }

        /// <summary>
        /// The detector initiating the interaction.
        /// </summary>
        public InteractionDetector Detector { get; }

        /// <summary>
        /// The camera used for detection.
        /// </summary>
        public Camera Camera { get; }

        /// <summary>
        /// The interactor world position if available.
        /// </summary>
        public Vector3 InteractorPosition =>
            Interactor != null ? Interactor.transform.position : Vector3.zero;

        #endregion

        #region Constructors

        /// <summary>
        /// Creates a new interaction context.
        /// </summary>
        /// <param name="interactor">The interactor GameObject.</param>
        /// <param name="inventory">The inventory associated with the interactor.</param>
        /// <param name="detector">The interaction detector.</param>
        /// <param name="camera">The camera used for detection.</param>
        public InteractionContext(
            GameObject interactor,
            Inventory inventory,
            InteractionDetector detector,
            Camera camera)
        {
            Interactor = interactor;
            Inventory = inventory;
            Detector = detector;
            Camera = camera;
        }

        #endregion
    }
}
