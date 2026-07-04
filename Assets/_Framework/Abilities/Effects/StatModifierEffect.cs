using System;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Applies a temporary/permanent stat modifier to targets through the
    /// <see cref="IStatModifierReceiver"/> seam, keeping Abilities off Framework.Stats. New in the
    /// framework: modeled on RPG-master's <c>IModifierProvider</c> decoupling (IModifierProvider.cs); the
    /// game bridges the payload into <c>BaseStats</c>' modifier pipeline.
    /// </summary>
    [CreateAssetMenu(fileName = "StatModifierEffect", menuName = "Framework/Abilities/Effects/Apply Stat Modifier")]
    public class StatModifierEffect : EffectStrategy
    {
        [SerializeField] private AbilityStatModifier _modifier;

        public override void StartEffect(AbilityData data, Action onFinished)
        {
            if (data.Targets != null)
            {
                foreach (GameObject target in data.Targets)
                {
                    if (target == null) continue;

                    // GetComponent (not TryGetComponent) for reliable interface resolution.
                    var receiver = target.GetComponent<IStatModifierReceiver>();
                    receiver?.ApplyModifier(in _modifier);
                }
            }

            onFinished?.Invoke();
        }
    }
}
