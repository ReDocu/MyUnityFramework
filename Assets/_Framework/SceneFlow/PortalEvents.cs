using Framework.Core;

namespace Framework.SceneFlow
{
    /// <summary>
    /// Raised after the fade-out, before the destination scene loads — subscribe to persist
    /// game state (e.g. trigger a save). Replaces the former <c>Portal.BeforeTransition</c>
    /// static event with an <see cref="EventBus{T}"/> message.
    /// </summary>
    public readonly struct PortalTransitionStarting : IEvent
    {
        /// <summary>The portal driving the transition.</summary>
        public readonly Portal Portal;

        public PortalTransitionStarting(Portal portal) => Portal = portal;
    }

    /// <summary>
    /// Raised after the destination scene has loaded, before the traveller is placed at the
    /// exit portal — subscribe to restore game state (e.g. trigger a load). Replaces the
    /// former <c>Portal.AfterTransition</c> static event.
    /// </summary>
    public readonly struct PortalTransitionCompleted : IEvent
    {
        /// <summary>The portal that drove the transition (about to be destroyed).</summary>
        public readonly Portal Portal;

        public PortalTransitionCompleted(Portal portal) => Portal = portal;
    }
}
