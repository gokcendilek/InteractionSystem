using System.Text;
using UnityEngine;
using UnityEngine.UI;
using InteractionSystem.Runtime.Player;

namespace InteractionSystem.Runtime.UI
{
    /// <summary>
    /// Simple inventory UI list for key items.
    /// </summary>
    public class InventoryUI : MonoBehaviour
    {
        #region Fields

        [SerializeField] private Inventory m_Inventory;
        [SerializeField] private Text m_ListText;
        [SerializeField] private string m_EmptyText = "No items";

        #endregion

        #region Unity Methods

        private void OnEnable()
        {
            if (m_Inventory == null)
            {
                Debug.LogError($"{nameof(InventoryUI)}: Inventory reference is missing.");
                return;
            }

            m_Inventory.OnInventoryChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (m_Inventory == null)
            {
                return;
            }

            m_Inventory.OnInventoryChanged -= Refresh;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Refreshes the inventory list text.
        /// </summary>
        public void Refresh()
        {
            if (m_ListText == null)
            {
                Debug.LogError($"{nameof(InventoryUI)}: List Text reference is missing.");
                return;
            }

            if (m_Inventory == null || m_Inventory.Keys.Count == 0)
            {
                m_ListText.text = m_EmptyText;
                return;
            }

            var builder = new StringBuilder();
            for (int i = 0; i < m_Inventory.Keys.Count; i++)
            {
                var key = m_Inventory.Keys[i];
                if (key == null)
                {
                    continue;
                }

                builder.AppendLine(string.IsNullOrWhiteSpace(key.DisplayName)
                    ? key.name
                    : key.DisplayName);
            }

            m_ListText.text = builder.Length == 0 ? m_EmptyText : builder.ToString();
        }

        #endregion
    }
}
