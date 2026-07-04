using Unity.Entities;
using UnityEngine;

namespace Framework.DOTS
{
    /// <summary>
    /// Authoring component that bakes a <see cref="Lifetime"/> onto the entity, destroying it
    /// after the given number of seconds at runtime.
    /// </summary>
    public class LifetimeAuthoring : MonoBehaviour
    {
        [SerializeField] private float seconds = 10f;

        private class Baker : Baker<LifetimeAuthoring>
        {
            public override void Bake(LifetimeAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.None);
                AddComponent(entity, new Lifetime { Value = authoring.seconds });
            }
        }
    }
}
