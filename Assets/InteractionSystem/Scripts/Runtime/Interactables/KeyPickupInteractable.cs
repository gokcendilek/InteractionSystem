using UnityEngine;
using InteractionSystem.Runtime.Core;
using InteractionSystem.ScriptableObjects.Items;

namespace InteractionSystem.Runtime.Interactables
{
    /// <summary>
    /// Instant pickup for key items.
    /// </summary>
    public class KeyPickupInteractable : InstantInteractableBase
    {
        #region Fields

        [SerializeField] private KeyDefinition m_KeyDefinition;
        [SerializeField] private string m_PickupPrompt = "Press E to Pick Up";
        [SerializeField] private string m_PickedUpPrompt = "Already collected";

        private bool m_IsCollected;

        #endregion

        #region Methods

        protected override bool CanInteract(InteractionContext context)
        {
            return !m_IsCollected;
        }

        protected override string GetAvailablePrompt(InteractionContext context)
        {
            return m_PickupPrompt;
        }

        protected override string GetBlockedPrompt(InteractionContext context)
        {
            return m_PickedUpPrompt;
        }

        protected override void Interact(InteractionContext context)
        {
            if (m_IsCollected)
            {
                Debug.LogWarning($"{nameof(KeyPickupInteractable)}: Key already collected.");
                return;
            }

            if (m_KeyDefinition == null)
            {
                Debug.LogError($"{nameof(KeyPickupInteractable)}: Key definition is missing.");
                return;
            }

            if (context.Inventory == null)
            {
                Debug.LogError($"{nameof(KeyPickupInteractable)}: Inventory reference is missing.");
                return;
            }

            context.Inventory.AddKey(m_KeyDefinition);
            m_IsCollected = true;
            Destroy(gameObject);
        }

        #endregion
    }
}
