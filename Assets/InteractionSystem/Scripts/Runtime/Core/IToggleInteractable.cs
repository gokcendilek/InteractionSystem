namespace InteractionSystem.Runtime.Core
{
    /// <summary>
    /// Contract for toggleable interactions.
    /// </summary>
    public interface IToggleInteractable : IInteractable
    {
        /// <summary>
        /// Current toggle state.
        /// </summary>
        bool IsOn { get; }
    }
}
