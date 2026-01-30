using UnityEngine;
using InteractionSystem.Runtime.Core;
using InteractionSystem.ScriptableObjects.Items;

namespace InteractionSystem.Runtime.Interactables
{
    /// <summary>
    /// Toggleable door with optional lock.
    /// </summary>
    public class DoorInteractable : ToggleInteractableBase
    {
        #region Fields

        [SerializeField] private bool m_IsLocked = true;
        [SerializeField] private KeyDefinition m_RequiredKey;
        [SerializeField] private string m_OpenPrompt = "Press E to Open";
        [SerializeField] private string m_ClosePrompt = "Press E to Close";
        [SerializeField] private string m_LockedPrompt = "Locked - Key Required";
        [SerializeField] private Transform m_DoorTransform;
        [SerializeField] private Vector3 m_OpenRotation = new Vector3(0f, 90f, 0f);
        [SerializeField] private Vector3 m_ClosedRotation = Vector3.zero;
        [SerializeField] private bool m_UseLocalRotation = true;

        #endregion

        #region Methods

        /// <summary>
        /// Opens the door if it is unlocked.
        /// </summary>
        public void Open()
        {
            if (m_IsLocked)
            {
                Debug.LogWarning($"{nameof(DoorInteractable)}: Door is locked.");
                return;
            }

            SetState(true, new InteractionContext(null, null, null, null));
        }

        /// <summary>
        /// Closes the door.
        /// </summary>
        public void Close()
        {
            SetState(false, new InteractionContext(null, null, null, null));
        }

        /// <summary>
        /// Toggles the door state if it is unlocked.
        /// </summary>
        public void Toggle()
        {
            if (m_IsLocked)
            {
                Debug.LogWarning($"{nameof(DoorInteractable)}: Door is locked.");
                return;
            }

            ToggleState(new InteractionContext(null, null, null, null));
        }

        protected override bool CanInteract(InteractionContext context)
        {
            if (!m_IsLocked)
            {
                return true;
            }

            return HasRequiredKey(context);
        }

        protected override void Interact(InteractionContext context)
        {
            if (m_IsLocked && !HasRequiredKey(context))
            {
                return;
            }

            if (m_IsLocked && HasRequiredKey(context))
            {
                m_IsLocked = false;
            }

            ToggleState(context);
        }

        protected override string GetAvailablePrompt(InteractionContext context)
        {
            return IsOn ? m_ClosePrompt : m_OpenPrompt;
        }

        protected override string GetBlockedPrompt(InteractionContext context)
        {
            return m_LockedPrompt;
        }

        protected override void OnToggled(InteractionContext context, bool isOn)
        {
            if (m_DoorTransform == null)
            {
                Debug.LogError($"{nameof(DoorInteractable)}: Door transform is missing.");
                return;
            }

            Vector3 rotation = isOn ? m_OpenRotation : m_ClosedRotation;
            if (m_UseLocalRotation)
            {
                m_DoorTransform.localEulerAngles = rotation;
            }
            else
            {
                m_DoorTransform.eulerAngles = rotation;
            }
        }

        private bool HasRequiredKey(InteractionContext context)
        {
            if (m_RequiredKey == null)
            {
                Debug.LogError($"{nameof(DoorInteractable)}: Required key is missing.");
                return false;
            }

            if (context.Inventory == null)
            {
                Debug.LogError($"{nameof(DoorInteractable)}: Inventory reference is missing.");
                return false;
            }

            return context.Inventory.HasKey(m_RequiredKey);
        }

        #endregion
    }
}
