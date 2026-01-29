using UnityEngine;

namespace InteractionSystem.Runtime.Core
{
    /// <summary>
    /// Contract for all interactable objects in the world.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>
        /// The transform used for distance checks.
        /// </summary>
        Transform InteractionTransform { get; }

        /// <summary>
        /// Returns whether interaction is allowed for the given context.
        /// </summary>
        /// <param name="context">The interaction context.</param>
        /// <returns>True if interaction is allowed.</returns>
        bool CanInteract(InteractionContext context);

        /// <summary>
        /// Returns the prompt text to show for the given context.
        /// </summary>
        /// <param name="context">The interaction context.</param>
        /// <returns>Prompt text.</returns>
        string GetPrompt(InteractionContext context);

        /// <summary>
        /// Executes the interaction.
        /// </summary>
        /// <param name="context">The interaction context.</param>
        void Interact(InteractionContext context);
    }
}
