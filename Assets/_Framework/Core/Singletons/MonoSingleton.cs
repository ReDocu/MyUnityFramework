using UnityEngine;

namespace Framework.Core
{
    /// <summary>
    /// Scene-scoped singleton <see cref="MonoBehaviour"/>. The instance is destroyed
    /// when its scene unloads. Access lazily creates one if none exists in the scene.
    /// <para>Canonicalizes the ~15 hand-rolled singletons found across the example corpus.</para>
    /// </summary>
    [DisallowMultipleComponent]
    public abstract class MonoSingleton<T> : SingletonBehaviour<T> where T : MonoSingleton<T>
    {
    }
}
