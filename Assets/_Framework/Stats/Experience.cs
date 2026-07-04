using System;
using Framework.Persistence;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Framework.Stats
{
    /// <summary>
    /// Accumulates experience points and persists them. <see cref="BaseStats"/> subscribes to
    /// <see cref="OnExperienceGained"/> to recompute the level. Modernized from RPG-master's
    /// <c>Experience</c>: JToken-based <see cref="ISaveable"/> (was BinaryFormatter-bound),
    /// null-safe event, and the debug "hold E to gain XP" hack removed.
    /// </summary>
    [DisallowMultipleComponent]
    public class Experience : MonoBehaviour, ISaveable
    {
        [field: SerializeField] public float Points { get; private set; }

        /// <summary>Raised whenever points are added.</summary>
        public event Action OnExperienceGained;

        public void GainExperience(float amount)
        {
            Points += amount;
            OnExperienceGained?.Invoke();
        }

        public float GetPoints() => Points;

        public JToken CaptureState() => new JValue(Points);

        public void RestoreState(JToken state) => Points = state.ToObject<float>();
    }
}
