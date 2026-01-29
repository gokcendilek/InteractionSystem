using UnityEngine;
using UnityEngine.UI;

namespace InteractionSystem.Runtime.UI
{
    /// <summary>
    /// Displays interaction prompts and hold progress.
    /// </summary>
    public class InteractionPromptUI : MonoBehaviour
    {
        #region Fields

        [SerializeField] private GameObject m_Root;
        [SerializeField] private Text m_PromptText;
        [SerializeField] private Image m_HoldProgressImage;

        [SerializeField] private string m_OutOfRangeText = "Out of range";
        [SerializeField] private Color m_NormalColor = Color.white;
        [SerializeField] private Color m_DisabledColor = Color.red;
        [SerializeField] private Color m_OutOfRangeColor = Color.gray;

        #endregion

        #region Methods

        /// <summary>
        /// Shows a prompt with state coloring.
        /// </summary>
        /// <param name="text">Prompt text.</param>
        /// <param name="canInteract">Whether interaction is allowed.</param>
        public void ShowPrompt(string text, bool canInteract)
        {
            if (m_PromptText == null)
            {
                Debug.LogError($"{nameof(InteractionPromptUI)}: Prompt Text reference is missing.");
                return;
            }

            SetRootActive(true);
            m_PromptText.text = text;
            m_PromptText.color = canInteract ? m_NormalColor : m_DisabledColor;
        }

        /// <summary>
        /// Shows the out-of-range feedback.
        /// </summary>
        public void ShowOutOfRange()
        {
            if (m_PromptText == null)
            {
                Debug.LogError($"{nameof(InteractionPromptUI)}: Prompt Text reference is missing.");
                return;
            }

            SetRootActive(true);
            m_PromptText.text = m_OutOfRangeText;
            m_PromptText.color = m_OutOfRangeColor;
            SetHoldProgress(0f);
        }

        /// <summary>
        /// Hides the prompt and resets progress.
        /// </summary>
        public void Hide()
        {
            SetRootActive(false);
            SetHoldProgress(0f);
        }

        /// <summary>
        /// Updates the hold progress UI.
        /// </summary>
        /// <param name="progress">Normalized progress (0-1).</param>
        public void SetHoldProgress(float progress)
        {
            if (m_HoldProgressImage == null)
            {
                return;
            }

            m_HoldProgressImage.fillAmount = Mathf.Clamp01(progress);
        }

        private void SetRootActive(bool isActive)
        {
            if (m_Root != null)
            {
                m_Root.SetActive(isActive);
            }
            else
            {
                gameObject.SetActive(isActive);
            }
        }

        #endregion
    }
}
