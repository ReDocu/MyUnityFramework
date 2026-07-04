using UnityEngine;

namespace Framework.Core
{
    /// <summary>
    /// Cross-scene singleton <see cref="MonoBehaviour"/> that survives scene loads via
    /// <see cref="Object.DontDestroyOnLoad"/> and self-deduplicates on <c>Awake</c>.
    /// <para>Replaces the repeated <c>MusicPlayer</c>/<c>GameSession</c>/<c>AudioManager</c>
    /// DontDestroyOnLoad idioms across the example corpus.</para>
    /// </summary>
    [DisallowMultipleComponent]
    public abstract class PersistentSingleton<T> : SingletonBehaviour<T> where T : PersistentSingleton<T>
    {
        [Tooltip("Move this object to the scene root on Awake (required for DontDestroyOnLoad to apply).")]
        [SerializeField] private bool _unparentOnAwake = true;

        protected override void OnInstanceRegistered()
        {
            if (_unparentOnAwake && transform.parent != null) transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
    }
}
