using System;
using Framework.Core;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Instantiates a VFX/marker prefab at the targeted point with optional auto-destroy. Modernized from
    /// RPG-master's <c>SpawnTargetPrefabEffect</c> (SpawnTargetPrefabEffect.cs): the destroy delay uses
    /// Core's <see cref="CoroutineRunner.RunAfterDelay"/> instead of an SO-hosted coroutine
    /// (ScriptableObjects cannot run coroutines).
    /// </summary>
    [CreateAssetMenu(fileName = "SpawnPrefabAtTargetEffect", menuName = "Framework/Abilities/Effects/Spawn Prefab At Target")]
    public class SpawnPrefabAtTargetEffect : EffectStrategy
    {
        [SerializeField] private Transform _prefabToSpawn;
        [SerializeField] private float _destroyDelay = -1f;

        public override void StartEffect(AbilityData data, Action onFinished)
        {
            if (_prefabToSpawn != null)
            {
                Transform instance = Instantiate(_prefabToSpawn);
                instance.position = data.TargetedPoint;

                if (_destroyDelay > 0f)
                {
                    GameObject spawned = instance.gameObject;
                    CoroutineRunner.RunAfterDelay(_destroyDelay, () =>
                    {
                        if (spawned != null) Destroy(spawned);
                    });
                }
            }

            onFinished?.Invoke();
        }
    }
}
