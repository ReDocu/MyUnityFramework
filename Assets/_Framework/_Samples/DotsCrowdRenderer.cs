using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Minimal hybrid renderer for the DOTS demo: draws every LocalTransform entity in the
    /// default world as a GPU instance via <see cref="Graphics.RenderMeshInstanced"/>, so no
    /// com.unity.entities.graphics package is required. Batches in groups of 1023 (API limit).
    /// </summary>
    public sealed class DotsCrowdRenderer : MonoBehaviour
    {
        private const int MaxInstancesPerBatch = 1023;

        [SerializeField] private Mesh _mesh;
        [SerializeField] private Material _material;
        [SerializeField] private Vector3 _instanceScale = new Vector3(0.6f, 0.6f, 0.6f);

        private Matrix4x4[] _batch;
        private EntityQuery _query;
        private bool _queryBuilt;

        public Mesh Mesh => _mesh;
        public Material Material => _material;

        private void OnDestroy()
        {
            if (_queryBuilt) _query.Dispose();
        }

        private void Update()
        {
            World world = World.DefaultGameObjectInjectionWorld;
            if (world == null || _mesh == null || _material == null) return;

            if (!_queryBuilt)
            {
                _query = world.EntityManager.CreateEntityQuery(ComponentType.ReadOnly<LocalTransform>());
                _queryBuilt = true;
            }

            using NativeArray<LocalTransform> transforms = _query.ToComponentDataArray<LocalTransform>(Allocator.Temp);
            if (transforms.Length == 0) return;

            _batch ??= new Matrix4x4[MaxInstancesPerBatch];
            var renderParams = new RenderParams(_material);

            int cursor = 0;
            while (cursor < transforms.Length)
            {
                int batchSize = Mathf.Min(MaxInstancesPerBatch, transforms.Length - cursor);
                for (int i = 0; i < batchSize; i++)
                {
                    LocalTransform lt = transforms[cursor + i];
                    _batch[i] = Matrix4x4.TRS(lt.Position, lt.Rotation, _instanceScale);
                }

                Graphics.RenderMeshInstanced(renderParams, _mesh, 0, _batch, batchSize);
                cursor += batchSize;
            }
        }
    }
}
