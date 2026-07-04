using Unity.Entities;
using UnityEngine;

namespace Framework.DOTS
{
    /// <summary>
    /// Authoring component for a moving agent entity: bakes <see cref="MovementSpeed"/> and a
    /// <see cref="Destination"/> initialized to the authoring position, plus an optional
    /// <see cref="WanderArea"/> so the agent keeps picking random destinations.
    /// </summary>
    public class MovementAgentAuthoring : MonoBehaviour
    {
        [SerializeField] private float speed = 5f;

        [Header("Wander (optional)")]
        [SerializeField] private bool wander;
        [SerializeField] private Vector3 wanderMin = Vector3.zero;
        [SerializeField] private Vector3 wanderMax = new Vector3(100f, 0f, 100f);
        [SerializeField] private float arrivalThreshold = 0.1f;

        private class Baker : Baker<MovementAgentAuthoring>
        {
            public override void Bake(MovementAgentAuthoring authoring)
            {
                var entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent(entity, new MovementSpeed { Value = authoring.speed });
                AddComponent(entity, new Destination { Value = authoring.transform.position });

                if (authoring.wander)
                {
                    AddComponent(entity, new WanderArea
                    {
                        Min = authoring.wanderMin,
                        Max = authoring.wanderMax,
                        ArrivalThreshold = authoring.arrivalThreshold
                    });
                }
            }
        }
    }
}
