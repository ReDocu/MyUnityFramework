using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Spawn-socket seam for <see cref="SpawnProjectileEffect"/>, replacing RPG-master's hard
    /// <c>Fighter.GetHandTransform(isRightHand)</c> lookup (Fighter.cs:100, SpawnProjectileEffect.cs:18-19).
    /// If no implementer is present on the caster, the effect falls back to the caster transform.
    /// </summary>
    public interface IProjectileOrigin
    {
        /// <summary>The transform a projectile should spawn from (e.g. a hand/muzzle socket).</summary>
        Transform GetProjectileOrigin(bool rightHand = true);
    }
}
