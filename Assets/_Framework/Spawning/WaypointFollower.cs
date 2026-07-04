using Framework.Pooling;
using UnityEngine;

namespace Framework.Spawning
{
    /// <summary>
    /// Moves a spawned object along a list of waypoints, then returns it to the pool (not Destroy).
    /// Pool-aware: resets its index in <see cref="OnSpawned"/> since pooled instances are reused
    /// rather than recreated. Generalized from the starblaster / Laser-Defender waypoint followers.
    /// </summary>
    public sealed class WaypointFollower : MonoBehaviour, IPoolable
    {
        private Vector3[] _waypoints;
        private float _speed;
        private int _index;

        /// <summary>Start following <paramref name="waypoints"/> at <paramref name="speed"/> (call after spawn).</summary>
        public void Begin(Vector3[] waypoints, float speed)
        {
            _waypoints = waypoints;
            _speed = speed;
            _index = 0;
            if (_waypoints != null && _waypoints.Length > 0) transform.position = _waypoints[0];
        }

        private void Update()
        {
            if (_waypoints == null || _waypoints.Length == 0) return;

            if (_index < _waypoints.Length)
            {
                Vector3 target = _waypoints[_index];
                transform.position = Vector3.MoveTowards(transform.position, target, _speed * Time.deltaTime);
                if (transform.position == target) _index++;
            }
            else
            {
                PoolManager.Despawn(gameObject);
            }
        }

        public void OnSpawned() => _index = 0;
        public void OnDespawned() => _waypoints = null;
    }
}
