using System;
using System.Collections;
using Framework.Pooling;
using UnityEngine;

namespace Framework.Spawning
{
    /// <summary>
    /// Drives a sequence of <see cref="WaveConfigSO"/>s, spawning prefabs through the Pooling module
    /// (not Instantiate/Destroy) and raising C# events. Enemy-agnostic: it spawns prefabs and, if a
    /// <see cref="WaypointFollower"/> is present and the wave has a path, starts it — nothing about
    /// health/AI. Modernized from the starblaster / Laser-Defender spawners (pooling, events,
    /// explicit path injection instead of a global "current wave" lookup).
    /// </summary>
    public sealed class WaveSpawner : MonoBehaviour
    {
        [SerializeField] private WaveConfigSO[] _waves;
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private float _timeBetweenWaves = 1f;
        [SerializeField] private bool _loop;
        [SerializeField] private bool _prewarm = true;
        [SerializeField] private bool _autoStart = true;
        [Tooltip("Seed for spawn-delay randomness. 0 = nondeterministic.")]
        [SerializeField] private int _seed;

        public event Action<WaveConfigSO, int> OnWaveStarted;
        public event Action<GameObject, WaveConfigSO> OnEnemySpawned;
        public event Action OnAllWavesComplete;

        public bool IsRunning { get; private set; }
        private Coroutine _routine;
        private System.Random _random;

        private void Start()
        {
            if (_autoStart) StartWaves();
        }

        public void StartWaves()
        {
            if (IsRunning || _waves == null || _waves.Length == 0) return;

            if (_prewarm)
                foreach (WaveConfigSO wave in _waves)
                    if (wave != null && wave.Prefabs != null)
                        foreach (GameObject prefab in wave.Prefabs)
                            if (prefab != null) PoolManager.Prewarm(prefab, Mathf.Max(1, wave.ResolvedCount));

            _random = _seed != 0 ? new System.Random(_seed) : new System.Random();
            _routine = StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            IsRunning = true;
            do
            {
                for (int w = 0; w < _waves.Length; w++)
                {
                    WaveConfigSO wave = _waves[w];
                    if (wave == null) continue;

                    OnWaveStarted?.Invoke(wave, w);
                    int count = wave.ResolvedCount;
                    for (int i = 0; i < count; i++)
                    {
                        SpawnFrom(wave, i);
                        yield return new WaitForSeconds(wave.GetSpawnDelay(_random));
                    }
                    yield return new WaitForSeconds(_timeBetweenWaves);
                }
            } while (_loop);

            IsRunning = false;
            OnAllWavesComplete?.Invoke();
        }

        /// <summary>Spawn a single enemy from a wave immediately (bypasses timing). Returns the instance.</summary>
        public GameObject SpawnFrom(WaveConfigSO wave, int index = 0)
        {
            if (wave == null) return null;
            GameObject prefab = wave.GetPrefab(index);
            if (prefab == null) return null;

            Vector3 position = wave.HasPath
                ? wave.Waypoints[0]
                : (_spawnPoint != null ? _spawnPoint.position : transform.position);

            GameObject instance = PoolManager.Spawn(prefab, position, Quaternion.identity);
            if (instance != null && wave.HasPath && instance.TryGetComponent(out WaypointFollower follower))
                follower.Begin(wave.Waypoints, wave.MoveSpeed);

            OnEnemySpawned?.Invoke(instance, wave);
            return instance;
        }

        private void OnDisable()
        {
            if (_routine != null) { StopCoroutine(_routine); _routine = null; }
            IsRunning = false;
        }
    }
}
