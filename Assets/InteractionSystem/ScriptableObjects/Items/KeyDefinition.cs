using UnityEngine;

namespace InteractionSystem.ScriptableObjects.Items
{
    /// <summary>
    /// Definition for a key item.
    /// </summary>
    [CreateAssetMenu(menuName = "InteractionSystem/Items/Key", fileName = "KeyDefinition")]
    public class KeyDefinition : ItemDefinition
    {
        #region Properties

        /// <summary>
        /// Key identifier used by locked objects.
        /// </summary>
        public string KeyId => ItemId;

        #endregion
    }
}
