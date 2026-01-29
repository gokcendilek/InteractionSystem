using UnityEngine;

namespace InteractionSystem.Runtime.Core
{
    /// <summary>
    /// Base class for toggle interactions.
    /// </summary>
    public abstract class ToggleInteractableBase : InteractableBase, IToggleInteractable
    {
        #region Fields

        [SerializeField] private bool m_IsOn;
        [SerializeField] private string m_OnPrompt = "Press E to Turn Off";
        [SerializeField] private string m_OffPrompt = "Press E to Turn On";

        #endregion

        #region Properties

        /// <summary>
        /// Current toggle state.
        /// </summary>
        public bool IsOn => m_IsOn;

        #endregion

        #region Methods

        protected void ToggleState(InteractionContext context)
        {
            SetState(!m_IsOn, context);
        }

        protected void SetState(bool isOn, InteractionContext context)
        {
            if (m_IsOn == isOn)
            {
                return;
            }

            m_IsOn = isOn;
            OnToggled(context, m_IsOn);
        }

        protected abstract void OnToggled(InteractionContext context, bool isOn);

        protected override void Interact(InteractionContext context)
        {
            ToggleState(context);
        }

        protected override string GetAvailablePrompt(InteractionContext context)
        {
            return m_IsOn ? m_OnPrompt : m_OffPrompt;
        }

        #endregion

        #region Interface Implementations

        bool IToggleInteractable.IsOn => m_IsOn;

        #endregion
    }
}
