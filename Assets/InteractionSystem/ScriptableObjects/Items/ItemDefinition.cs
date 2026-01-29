using UnityEngine;

namespace InteractionSystem.ScriptableObjects.Items
{
    /// <summary>
    /// Base definition for an item stored as a ScriptableObject.
    /// </summary>
    public abstract class ItemDefinition : ScriptableObject
    {
        #region Fields

        [SerializeField] private string m_ItemId;
        [SerializeField] private string m_DisplayName;
        [SerializeField] private Sprite m_Icon;

        #endregion

        #region Properties

        /// <summary>
        /// Unique item identifier.
        /// </summary>
        public string ItemId => m_ItemId;

        /// <summary>
        /// Display name for UI.
        /// </summary>
        public string DisplayName => m_DisplayName;

        /// <summary>
        /// Optional icon for UI.
        /// </summary>
        public Sprite Icon => m_Icon;

        #endregion
    }
}
