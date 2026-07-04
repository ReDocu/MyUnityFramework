using Framework.Audio;
using Framework.Core;
using Framework.Persistence;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Sample cross-module listener: subscribes to the Core <see cref="EventBus{T}"/> for
    /// <see cref="ProjectileSpawnedEvent"/>, counts spawns, plays a sound through the Audio module,
    /// and persists the running total through the Persistence module (<see cref="ISaveable"/> +
    /// a <see cref="SaveableEntity"/> on the same GameObject).
    /// </summary>
    [RequireComponent(typeof(SaveableEntity))]
    public sealed class SpawnTracker : MonoBehaviour, ISaveable
    {
        [SerializeField] private SoundSO _blip;

        /// <summary>Total spawns counted (persisted across sessions).</summary>
        public int TotalSpawns { get; private set; }

        private void OnEnable() => EventBus<ProjectileSpawnedEvent>.Subscribe(HandleSpawned);
        private void OnDisable() => EventBus<ProjectileSpawnedEvent>.Unsubscribe(HandleSpawned);

        private void HandleSpawned(ProjectileSpawnedEvent evt)
        {
            TotalSpawns++;
            if (_blip != null && AudioManager.HasInstance)
                AudioManager.Instance.Play(_blip, evt.Position);
        }

        public JToken CaptureState() => new JValue(TotalSpawns);

        public void RestoreState(JToken state) => TotalSpawns = state.ToObject<int>();
    }
}
