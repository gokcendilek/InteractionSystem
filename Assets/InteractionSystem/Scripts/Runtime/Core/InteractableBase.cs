using UnityEngine;

namespace InteractionSystem.Runtime.Core
{
    /// <summary>
    /// Base class for all interactable objects.
    /// </summary>
    public abstract class InteractableBase : MonoBehaviour, IInteractable
    {
        #region Fields

        [SerializeField] private string m_DisplayName;
        [SerializeField] private string m_DefaultPrompt = "Press E to Interact";
        [SerializeField] private string m_BlockedPrompt = "Cannot interact";

        #endregion

        #region Properties

        /// <summary>
        /// A display name for UI prompts.
        /// </summary>
        protected string DisplayName =>
            string.IsNullOrWhiteSpace(m_DisplayName) ? gameObject.name : m_DisplayName;

        #endregion

        #region Methods

        /// <summary>
        /// Whether interaction is allowed.
        /// </summary>
        /// <param name="context">The interaction context.</param>
        /// <returns>True if interaction is allowed.</returns>
        protected virtual bool CanInteract(InteractionContext context)
        {
            return true;
        }

        /// <summary>
        /// Returns the prompt when interaction is available.
        /// </summary>
        /// <param name="context">The interaction context.</param>
        /// <returns>Prompt text.</returns>
        protected virtual string GetAvailablePrompt(InteractionContext context)
        {
            return m_DefaultPrompt;
        }

        /// <summary>
        /// Returns the prompt when interaction is blocked.
        /// </summary>
        /// <param name="context">The interaction context.</param>
        /// <returns>Prompt text.</returns>
        protected virtual string GetBlockedPrompt(InteractionContext context)
        {
            return m_BlockedPrompt;
        }

        /// <summary>
        /// Executes the interaction.
        /// </summary>
        /// <param name="context">The interaction context.</param>
        protected abstract void Interact(InteractionContext context);

        /// <summary>
        /// Returns the prompt text for the given context.
        /// </summary>
        /// <param name="context">The interaction context.</param>
        /// <returns>Prompt text.</returns>
        protected virtual string GetPrompt(InteractionContext context)
        {
            bool canInteract = CanInteract(context);
            return canInteract ? GetAvailablePrompt(context) : GetBlockedPrompt(context);
        }

        #endregion

        #region Interface Implementations

        Transform IInteractable.InteractionTransform => transform;

        bool IInteractable.CanInteract(InteractionContext context)
        {
            return CanInteract(context);
        }

        string IInteractable.GetPrompt(InteractionContext context)
        {
            return GetPrompt(context);
        }

        void IInteractable.Interact(InteractionContext context)
        {
            Interact(context);
        }

        #endregion
    }
}
