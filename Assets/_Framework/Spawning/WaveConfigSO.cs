using UnityEngine;

namespace Framework.Spawning
{
    /// <summary>
    /// Data asset describing one spawn wave: which prefab(s), how many, spawn cadence (with
    /// variance), move speed, and an optional waypoint path. Synthesized from the starblaster /
    /// Laser-Defender wave configs — game-agnostic, self-contained (waypoints stored as
    /// <see cref="Vector3"/>[] data, not scene Transform references).
    /// </summary>
    [CreateAssetMenu(fileName = "WaveConfig", menuName = "Framework/Spawning/Wave Config")]
    public sealed class WaveConfigSO : ScriptableObject
    {
        [field: SerializeField] public GameObject[] Prefabs { get; private set; }
        [Tooltip("Enemies to spawn. If 0, defaults to the number of prefabs.")]
        [field: SerializeField] public int Count { get; private set; } = 5;
        [field: SerializeField] public float SpawnInterval { get; private set; } = 1f;
        [field: SerializeField] public float SpawnIntervalVariance { get; private set; }
        [field: SerializeField] public float MinSpawnInterval { get; private set; } = 0.2f;
        [field: SerializeField] public float MoveSpeed { get; private set; } = 5f;
        [Tooltip("Optional path the spawned objects follow (world positions).")]
        [field: SerializeField] public Vector3[] Waypoints { get; private set; }

        /// <summary>Enemies to spawn: explicit <see cref="Count"/>, or the prefab count if 0.</summary>
        public int ResolvedCount => Count > 0 ? Count : (Prefabs?.Length ?? 0);

        public bool HasPath => Waypoints != null && Waypoints.Length > 0;

        /// <summary>Prefab for spawn <paramref name="index"/> (round-robins over the prefab list).</summary>
        public GameObject GetPrefab(int index)
            => Prefabs == null || Prefabs.Length == 0 ? null : Prefabs[index % Prefabs.Length];

        [System.NonSerialized] private System.Random _defaultRandom;

        /// <summary>A randomized, clamped delay before the next spawn (internal non-seeded RNG).</summary>
        public float GetSpawnDelay() => GetSpawnDelay(_defaultRandom ??= new System.Random());

        /// <summary>A randomized, clamped delay before the next spawn. Same seed = same cadence.</summary>
        public float GetSpawnDelay(System.Random random)
        {
            float t = random != null ? (float)random.NextDouble() : 0.5f;
            float raw = Mathf.Lerp(SpawnInterval - SpawnIntervalVariance, SpawnInterval + SpawnIntervalVariance, t);
            return Mathf.Max(raw, MinSpawnInterval);
        }
    }
}
