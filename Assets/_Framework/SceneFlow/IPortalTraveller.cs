using UnityEngine;

namespace Framework.SceneFlow
{
    /// <summary>
    /// Implemented by whatever travels between <see cref="Portal"/>s (usually the player).
    /// Lets a portal reposition the traveller without knowing about NavMeshAgent,
    /// CharacterController or other movement components that must be toggled when teleporting.
    /// </summary>
    public interface IPortalTraveller
    {
        /// <summary>Teleport to the given world pose, handling any movement-component quirks.</summary>
        void Warp(Vector3 position, Quaternion rotation);
    }
}
