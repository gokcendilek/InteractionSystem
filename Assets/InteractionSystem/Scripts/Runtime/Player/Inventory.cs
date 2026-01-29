using System;
using System.Collections.Generic;
using UnityEngine;
using InteractionSystem.ScriptableObjects.Items;

namespace InteractionSystem.Runtime.Player
{
    /// <summary>
    /// Simple inventory for holding key items.
    /// </summary>
    public class Inventory : MonoBehaviour
    {
        #region Fields

        [SerializeField] private List<KeyDefinition> m_StartingKeys = new List<KeyDefinition>();

        private readonly List<KeyDefinition> m_Keys = new List<KeyDefinition>();
        private readonly HashSet<string> m_KeyIds = new HashSet<string>();

        #endregion

        #region Events

        /// <summary>
        /// Fired when inventory contents change.
        /// </summary>
        public event Action OnInventoryChanged;

        #endregion

        #region Properties

        /// <summary>
        /// Read-only list of owned keys.
        /// </summary>
        public IReadOnlyList<KeyDefinition> Keys => m_Keys;

        #endregion

        #region Unity Methods

        private void Awake()
        {
            InitializeStartingKeys();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Returns true if the inventory contains the given key.
        /// </summary>
        /// <param name="key">Key definition to check.</param>
        /// <returns>True if the key is owned.</returns>
        public bool HasKey(KeyDefinition key)
        {
            if (key == null)
            {
                Debug.LogError($"{nameof(Inventory)}: Key is null.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(key.KeyId))
            {
                Debug.LogError($"{nameof(Inventory)}: Key has an empty id.");
                return false;
            }

            return m_KeyIds.Contains(key.KeyId);
        }

        /// <summary>
        /// Adds a key to the inventory.
        /// </summary>
        /// <param name="key">Key definition to add.</param>
        public void AddKey(KeyDefinition key)
        {
            if (key == null)
            {
                Debug.LogError($"{nameof(Inventory)}: Key is null.");
                return;
            }

            if (string.IsNullOrWhiteSpace(key.KeyId))
            {
                Debug.LogError($"{nameof(Inventory)}: Key has an empty id.");
                return;
            }

            if (m_KeyIds.Contains(key.KeyId))
            {
                Debug.LogWarning($"{nameof(Inventory)}: Key '{key.KeyId}' already exists.");
                return;
            }

            m_KeyIds.Add(key.KeyId);
            m_Keys.Add(key);
            OnInventoryChanged?.Invoke();
        }

        private void InitializeStartingKeys()
        {
            if (m_StartingKeys == null)
            {
                return;
            }

            for (int i = 0; i < m_StartingKeys.Count; i++)
            {
                AddKey(m_StartingKeys[i]);
            }
        }

        #endregion
    }
}

