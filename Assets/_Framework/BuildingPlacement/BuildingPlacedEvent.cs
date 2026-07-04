using Framework.Core;
using UnityEngine;

namespace Framework.BuildingPlacement
{
    /// <summary>
    /// Readonly <see cref="IEvent"/> raised on the Core <see cref="EventBus{T}"/> after a building is
    /// successfully committed: <c>{Definition, Position, Instance}</c>. Consumed by minimap, fog-of-war,
    /// economy-audit and tutorial listeners.
    /// <para>
    /// Generalizes urts-course's <c>BuildingSpawnEvent</c>/<c>PlaceholderSpawnEvent</c> and
    /// RealTimeStrategy's static <c>Building.ServerOnBuildingSpawned</c> (Building.cs:14). Modernized to a
    /// decoupled, allocation-free struct flowing through the typed bus instead of a static component
    /// event or a Mirror network callback.
    /// </para>
    /// </summary>
    public readonly struct BuildingPlacedEvent : IEvent
    {
        /// <summary>The definition that was placed.</summary>
        public readonly BuildingDefinitionSO Definition;

        /// <summary>World position the building was committed at.</summary>
        public readonly Vector3 Position;

        /// <summary>The instantiated building instance.</summary>
        public readonly GameObject Instance;

        public BuildingPlacedEvent(BuildingDefinitionSO definition, Vector3 position, GameObject instance)
        {
            Definition = definition;
            Position = position;
            Instance = instance;
        }
    }
}
