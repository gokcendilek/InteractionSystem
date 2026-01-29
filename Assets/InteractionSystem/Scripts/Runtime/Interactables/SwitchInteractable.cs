using UnityEngine;
using UnityEngine.Events;
using InteractionSystem.Runtime.Core;

namespace InteractionSystem.Runtime.Interactables
{
    /// <summary>
    /// Toggleable switch that can trigger events.
    /// </summary>
    public class SwitchInteractable : ToggleInteractableBase
    {
        #region Fields

        [SerializeField] private string m_SwitchOnPrompt = "Press E to Turn Off";
        [SerializeField] private string m_SwitchOffPrompt = "Press E to Turn On";
        [SerializeField] private UnityEvent m_OnActivated;
        [SerializeField] private UnityEvent m_OnDeactivated;

        #endregion

        #region Methods

        protected override string GetAvailablePrompt(InteractionContext context)
        {
            return IsOn ? m_SwitchOnPrompt : m_SwitchOffPrompt;
        }

        protected override void OnToggled(InteractionContext context, bool isOn)
        {
            if (isOn)
            {
                m_OnActivated?.Invoke();
            }
            else
            {
                m_OnDeactivated?.Invoke();
            }
        }

        #endregion
    }
}
