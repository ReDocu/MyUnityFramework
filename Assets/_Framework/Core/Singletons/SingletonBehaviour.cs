using UnityEngine;

namespace Framework.Core
{
    /// <summary>
    /// Shared machinery for <see cref="MonoSingleton{T}"/> and <see cref="PersistentSingleton{T}"/>:
    /// the lazy find-or-create <see cref="Instance"/>, quit-safe <see cref="HasInstance"/>,
    /// Awake dedup, and instance teardown. Lifetime flavor (scene-scoped vs DontDestroyOnLoad)
    /// is decided by the <see cref="OnInstanceRegistered"/> hook.
    /// </summary>
    public abstract class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
    {
        private static T _instance;
        private static bool _isQuitting;

        /// <summary>True when an instance exists without forcing creation.</summary>
        public static bool HasInstance => _instance != null && !_isQuitting;

        /// <summary>The active instance. Lazily found or created (null while quitting).</summary>
        public static T Instance
        {
            get
            {
                if (_isQuitting) return null;
                if (_instance != null) return _instance;

                _instance = FindAnyObjectByType<T>();
                if (_instance == null)
                {
                    var go = new GameObject($"[{typeof(T).Name}]");
                    _instance = go.AddComponent<T>();
                }
                return _instance;
            }
        }

        protected virtual void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = (T)this;
            OnInstanceRegistered();
            OnSingletonAwake();
        }

        /// <summary>Runs right after this instance claims the singleton slot — lifetime setup only.</summary>
        protected virtual void OnInstanceRegistered() { }

        /// <summary>Override this instead of <c>Awake</c> for initialization logic.</summary>
        protected virtual void OnSingletonAwake() { }

        protected virtual void OnApplicationQuit() => _isQuitting = true;

        protected virtual void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }
    }
}
