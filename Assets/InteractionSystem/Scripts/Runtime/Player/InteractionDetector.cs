using UnityEngine;
using InteractionSystem.Runtime.Core;
using InteractionSystem.Runtime.UI;

namespace InteractionSystem.Runtime.Player
{
    /// <summary>
    /// Detects and executes interactions for the player.
    /// </summary>
    public class InteractionDetector : MonoBehaviour
    {
        #region Fields

        [SerializeField] private Camera m_PlayerCamera;
        [SerializeField] private float m_InteractionRange = 2.5f;
        [SerializeField] private float m_DetectionRange = 4f;
        [SerializeField] private LayerMask m_InteractableMask = ~0;
        [SerializeField] private KeyCode m_InteractKey = KeyCode.E;
        [SerializeField] private Inventory m_Inventory;
        [SerializeField] private InteractionPromptUI m_PromptUI;

        private const int k_DefaultColliderBufferSize = 32;

        private Collider[] m_ColliderBuffer;
        private IInteractable m_CurrentInteractable;
        private IHoldInteractable m_CurrentHoldInteractable;
        private float m_CurrentHoldTime;
        private bool m_IsHolding;

        #endregion

        #region Unity Methods

        private void Awake()
        {
            m_ColliderBuffer = new Collider[k_DefaultColliderBufferSize];

            if (m_PlayerCamera == null)
            {
                m_PlayerCamera = Camera.main;
            }

            if (m_PlayerCamera == null)
            {
                Debug.LogError($"{nameof(InteractionDetector)}: Player camera is missing.");
            }
        }

        private void Update()
        {
            InteractionContext context = CreateContext();
            IInteractable foundInteractable = FindInteractableInRange(context);

            if (!ReferenceEquals(foundInteractable, m_CurrentInteractable))
            {
                CancelHoldIfNeeded(context);
                m_CurrentInteractable = foundInteractable;
                m_CurrentHoldInteractable = m_CurrentInteractable as IHoldInteractable;
            }

            if (m_CurrentInteractable != null)
            {
                HandleCurrentInteractable(context);
                return;
            }

            HandleOutOfRange(context);
        }

        #endregion

        #region Methods

        private InteractionContext CreateContext()
        {
            return new InteractionContext(gameObject, m_Inventory, this, m_PlayerCamera);
        }

        private void HandleCurrentInteractable(InteractionContext context)
        {
            bool canInteract = m_CurrentInteractable.CanInteract(context);
            string prompt = m_CurrentInteractable.GetPrompt(context);

            if (m_PromptUI != null)
            {
                m_PromptUI.ShowPrompt(prompt, canInteract);
            }

            if (m_CurrentHoldInteractable != null)
            {
                HandleHoldInteraction(context, canInteract);
                return;
            }

            HandleInstantInteraction(context, canInteract);
        }

        private void HandleInstantInteraction(InteractionContext context, bool canInteract)
        {
            if (!canInteract)
            {
                return;
            }

            if (Input.GetKeyDown(m_InteractKey))
            {
                m_CurrentInteractable.Interact(context);
            }

            if (m_PromptUI != null)
            {
                m_PromptUI.SetHoldProgress(0f);
            }
        }

        private void HandleHoldInteraction(InteractionContext context, bool canInteract)
        {
            if (!canInteract)
            {
                CancelHoldIfNeeded(context);
                return;
            }

            if (Input.GetKey(m_InteractKey))
            {
                if (!m_IsHolding)
                {
                    m_IsHolding = true;
                    m_CurrentHoldTime = 0f;
                    m_CurrentHoldInteractable.OnHoldStart(context);
                }

                m_CurrentHoldTime += Time.deltaTime;
                float progress = m_CurrentHoldTime / m_CurrentHoldInteractable.HoldDuration;

                if (m_PromptUI != null)
                {
                    m_PromptUI.SetHoldProgress(progress);
                }

                if (progress >= 1f)
                {
                    CompleteHold(context);
                }
            }
            else
            {
                CancelHoldIfNeeded(context);
            }
        }

        private void CompleteHold(InteractionContext context)
        {
            if (!m_IsHolding)
            {
                return;
            }

            m_IsHolding = false;
            m_CurrentHoldTime = 0f;
            m_CurrentHoldInteractable.OnHoldComplete(context);

            if (m_PromptUI != null)
            {
                m_PromptUI.SetHoldProgress(0f);
            }
        }

        private void CancelHoldIfNeeded(InteractionContext context)
        {
            if (!m_IsHolding || m_CurrentHoldInteractable == null)
            {
                return;
            }

            m_IsHolding = false;
            m_CurrentHoldTime = 0f;
            m_CurrentHoldInteractable.OnHoldCancel(context);

            if (m_PromptUI != null)
            {
                m_PromptUI.SetHoldProgress(0f);
            }
        }

        private IInteractable FindInteractableInRange(InteractionContext context)
        {
            int count = Physics.OverlapSphereNonAlloc(
                context.InteractorPosition,
                m_InteractionRange,
                m_ColliderBuffer,
                m_InteractableMask,
                QueryTriggerInteraction.Collide);

            if (count <= 0)
            {
                return null;
            }

            IInteractable closestInteractable = null;
            float closestDistance = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                var collider = m_ColliderBuffer[i];
                if (collider == null)
                {
                    continue;
                }

                var interactable = collider.GetComponentInParent<IInteractable>();
                if (interactable == null)
                {
                    continue;
                }

                Transform targetTransform = interactable.InteractionTransform;
                if (targetTransform == null)
                {
                    Debug.LogError($"{nameof(InteractionDetector)}: Interactable has no transform.");
                    continue;
                }

                float distance = Vector3.Distance(context.InteractorPosition, targetTransform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestInteractable = interactable;
                }
            }

            return closestInteractable;
        }

        private void HandleOutOfRange(InteractionContext context)
        {
            CancelHoldIfNeeded(context);

            if (m_PromptUI == null || m_PlayerCamera == null)
            {
                if (m_PromptUI != null)
                {
                    m_PromptUI.Hide();
                }
                return;
            }

            Ray ray = new Ray(m_PlayerCamera.transform.position, m_PlayerCamera.transform.forward);
            if (Physics.Raycast(
                ray,
                out RaycastHit hit,
                m_DetectionRange,
                m_InteractableMask,
                QueryTriggerInteraction.Collide))
            {
                var interactable = hit.collider.GetComponentInParent<IInteractable>();
                if (interactable != null)
                {
                    float distance = Vector3.Distance(
                        context.InteractorPosition,
                        interactable.InteractionTransform.position);

                    if (distance > m_InteractionRange)
                    {
                        m_PromptUI.ShowOutOfRange();
                        return;
                    }
                }
            }

            m_PromptUI.Hide();
        }

        #endregion
    }
}


