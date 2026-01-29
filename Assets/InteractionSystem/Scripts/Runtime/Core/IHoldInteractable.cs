namespace InteractionSystem.Runtime.Core
{
    /// <summary>
    /// Contract for hold interactions.
    /// </summary>
    public interface IHoldInteractable : IInteractable
    {
        /// <summary>
        /// Duration required to complete the hold.
        /// </summary>
        float HoldDuration { get; }

        /// <summary>
        /// Called when holding starts.
        /// </summary>
        /// <param name="context">The interaction context.</param>
        void OnHoldStart(InteractionContext context);

        /// <summary>
        /// Called when holding completes successfully.
        /// </summary>
        /// <param name="context">The interaction context.</param>
        void OnHoldComplete(InteractionContext context);

        /// <summary>
        /// Called when holding is canceled.
        /// </summary>
        /// <param name="context">The interaction context.</param>
        void OnHoldCancel(InteractionContext context);
    }
}
