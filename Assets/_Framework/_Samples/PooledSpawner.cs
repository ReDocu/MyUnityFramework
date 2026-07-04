using System;
using Framework.Core;
using Framework.Pooling;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Self-running demo spawner that ties several Core systems together: a <see cref="StateMachine"/>
    /// alternates between a firing state and a cooldown state (each driven by a Core
    /// <see cref="CountdownTimer"/>); while firing it pulls pooled projectiles from
    /// <see cref="PoolManager"/> and broadcasts a <see cref="ProjectileSpawnedEvent"/> on the
    /// <see cref="EventBus{T}"/> so other systems (audio, counters, save) can react.
    /// </summary>
    public sealed class PooledSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject _projectilePrefab;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private int _prewarm = 8;
        [SerializeField] private float _fireInterval = 0.3f;
        [SerializeField] private float _fireDuration = 1.5f;
        [SerializeField] private float _cooldownDuration = 1f;

        private StateMachine _fsm;

        /// <summary>Projectiles fired since play started (handy for verification).</summary>
        public int SpawnedThisSession { get; private set; }

        /// <summary>Name of the active FSM state, or "none".</summary>
        public string CurrentStateName => _fsm?.CurrentState?.GetType().Name ?? "none";

        private void Start()
        {
            if (_projectilePrefab != null) PoolManager.Prewarm(_projectilePrefab, _prewarm);

            _fsm = new StateMachine();
            var firing = new FiringState(this);
            var cooldown = new CooldownState(this);
            firing.OnComplete = () => _fsm.ChangeState(cooldown);
            cooldown.OnComplete = () => _fsm.ChangeState(firing);
            _fsm.ChangeState(firing);
        }

        private void Update() => _fsm?.Tick(Time.deltaTime);

        /// <summary>Spawn one pooled projectile and broadcast the event. Returns the instance.</summary>
        public GameObject Fire()
        {
            if (_projectilePrefab == null) return null;

            Vector3 position = _muzzle != null ? _muzzle.position : transform.position;
            GameObject projectile = PoolManager.Spawn(_projectilePrefab, position, Quaternion.identity);
            SpawnedThisSession++;
            EventBus<ProjectileSpawnedEvent>.Raise(new ProjectileSpawnedEvent { Position = position });
            return projectile;
        }

        private sealed class FiringState : State
        {
            private readonly PooledSpawner _owner;
            private readonly CountdownTimer _fireTimer = new();
            private float _elapsed;

            public Action OnComplete;

            public FiringState(PooledSpawner owner) => _owner = owner;

            public override void Enter()
            {
                _elapsed = 0f;
                _fireTimer.Start(_owner._fireInterval);
            }

            public override void Tick(float deltaTime)
            {
                _elapsed += deltaTime;
                if (_fireTimer.Tick(deltaTime))
                {
                    _owner.Fire();
                    _fireTimer.Start(_owner._fireInterval);
                }
                if (_elapsed >= _owner._fireDuration) OnComplete?.Invoke();
            }
        }

        private sealed class CooldownState : State
        {
            private readonly PooledSpawner _owner;
            private readonly CountdownTimer _timer = new();

            public Action OnComplete;

            public CooldownState(PooledSpawner owner) => _owner = owner;

            public override void Enter() => _timer.Start(_owner._cooldownDuration);

            public override void Tick(float deltaTime)
            {
                if (_timer.Tick(deltaTime)) OnComplete?.Invoke();
            }
        }
    }
}
