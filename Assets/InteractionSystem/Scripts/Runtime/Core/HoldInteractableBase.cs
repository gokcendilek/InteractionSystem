using UnityEngine;

namespace InteractionSystem.Runtime.Core
{
    /// <summary>
    /// Base class for hold interactions.
    /// </summary>
    public abstract class HoldInteractableBase : InteractableBase, IHoldInteractable
    {
        #region Fields

        [SerializeField] private float m_HoldDuration = 2f;
        [SerializeField] private string m_HoldPrompt = "Hold E to Interact";

        private const float k_MinHoldDuration = 0.1f;

        #endregion

        #region Properties

        /// <summary>
        /// Duration required to complete the hold.
        /// </summary>
        public float HoldDuration => Mathf.Max(m_HoldDuration, k_MinHoldDuration);

        #endregion

        #region Methods

        protected virtual void OnHoldStart(InteractionContext context)
        {
        }

        protected virtual void OnHoldComplete(InteractionContext context)
        {
        }

        protected virtual void OnHoldCancel(InteractionContext context)
        {
        }

        protected override void Interact(InteractionContext context)
        {
            OnHoldComplete(context);
        }

        protected override string GetAvailablePrompt(InteractionContext context)
        {
            return m_HoldPrompt;
        }

        #endregion

        #region Interface Implementations

        float IHoldInteractable.HoldDuration => HoldDuration;

        void IHoldInteractable.OnHoldStart(InteractionContext context)
        {
            OnHoldStart(context);
        }

        void IHoldInteractable.OnHoldComplete(InteractionContext context)
        {
            OnHoldComplete(context);
        }

        void IHoldInteractable.OnHoldCancel(InteractionContext context)
        {
            OnHoldCancel(context);
        }

        #endregion
    }
}
