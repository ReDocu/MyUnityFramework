using System;
using Framework.Combat;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Spawns a projectile prefab from a hand/socket toward the targeted point or per target, wiring
    /// damage through the Combat seam. Modernized from RPG-master's <c>SpawnProjectileEffect</c>
    /// (SpawnProjectileEffect.cs): <c>Fighter.GetHandTransform</c> becomes the
    /// <see cref="IProjectileOrigin"/> seam (falling back to the caster transform), and
    /// <c>Projectile.SetTarget</c> becomes <see cref="IAbilityProjectile.Launch"/> carrying a
    /// <see cref="DamageInfo"/>. A spawned prefab that does not implement <see cref="IAbilityProjectile"/>
    /// is still instantiated but not armed.
    /// </summary>
    [CreateAssetMenu(fileName = "SpawnProjectileEffect", menuName = "Framework/Abilities/Effects/Spawn Projectile")]
    public class SpawnProjectileEffect : EffectStrategy
    {
        [SerializeField] private GameObject _projectilePrefab;
        [SerializeField] private float _damage = 10f;
        [SerializeField] private float _knockbackForce;
        [SerializeField] private bool _isRightHand = true;
        [SerializeField] private bool _useTargetPoint = true;

        public override void StartEffect(AbilityData data, Action onFinished)
        {
            if (_projectilePrefab != null)
            {
                Vector3 origin = ResolveOrigin(data);
                if (_useTargetPoint) SpawnForPoint(data, origin);
                else SpawnForTargets(data, origin);
            }

            onFinished?.Invoke();
        }

        private Vector3 ResolveOrigin(AbilityData data)
        {
            var provider = data.Caster.GetComponent<IProjectileOrigin>();
            Transform socket = provider?.GetProjectileOrigin(_isRightHand);
            return socket != null ? socket.position : data.User.transform.position;
        }

        private void SpawnForPoint(AbilityData data, Vector3 origin)
        {
            Vector3 point = data.TargetedPoint;
            var info = DamageInfo.FromTo(
                _damage, data.User, origin, point, data.User.transform.forward, _knockbackForce);
            Spawn(origin)?.Launch(in info, null, point);
        }

        private void SpawnForTargets(AbilityData data, Vector3 origin)
        {
            if (data.Targets == null) return;

            foreach (GameObject target in data.Targets)
            {
                if (target == null) continue;
                var damageable = target.GetComponent<IDamageable>();
                if (damageable == null) continue;

                Vector3 point = damageable.Transform.position;
                var info = DamageInfo.FromTo(
                    _damage, data.User, origin, point, data.User.transform.forward, _knockbackForce);
                Spawn(origin)?.Launch(in info, damageable, point);
            }
        }

        private IAbilityProjectile Spawn(Vector3 origin)
        {
            GameObject instance = Instantiate(_projectilePrefab, origin, Quaternion.identity);
            return instance.GetComponent<IAbilityProjectile>();
        }
    }
}
