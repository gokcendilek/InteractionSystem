using UnityEngine;
using InteractionSystem.Runtime.Core;
using InteractionSystem.ScriptableObjects.Items;

namespace InteractionSystem.Runtime.Interactables
{
    /// <summary>
    /// Hold-to-open chest that grants a single item once.
    /// </summary>
    public class ChestInteractable : HoldInteractableBase
    {
        #region Fields

        [SerializeField] private ItemDefinition m_ContainedItem;
        [SerializeField] private string m_OpenPrompt = "Hold E to Open";
        [SerializeField] private string m_OpenedPrompt = "Already opened";

        private bool m_IsOpened;

        #endregion

        #region Methods

        protected override bool CanInteract(InteractionContext context)
        {
            return !m_IsOpened;
        }

        protected override string GetAvailablePrompt(InteractionContext context)
        {
            return m_OpenPrompt;
        }

        protected override string GetBlockedPrompt(InteractionContext context)
        {
            return m_OpenedPrompt;
        }

        protected override void OnHoldComplete(InteractionContext context)
        {
            if (m_IsOpened)
            {
                Debug.LogWarning($"{nameof(ChestInteractable)}: Chest already opened.");
                return;
            }

            m_IsOpened = true;
            GrantItem(context);
        }

        private void GrantItem(InteractionContext context)
        {
            if (m_ContainedItem == null)
            {
                Debug.LogWarning($"{nameof(ChestInteractable)}: No item assigned.");
                return;
            }

            if (m_ContainedItem is KeyDefinition key)
            {
                if (context.Inventory == null)
                {
                    Debug.LogError($"{nameof(ChestInteractable)}: Inventory reference is missing.");
                    return;
                }

                context.Inventory.AddKey(key);
                return;
            }

            Debug.LogWarning(
                $"{nameof(ChestInteractable)}: Item '{m_ContainedItem.name}' is not a key.");
        }

        #endregion
    }
}
