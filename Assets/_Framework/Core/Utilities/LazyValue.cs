using System;

namespace Framework.Core
{
    /// <summary>
    /// A value that is initialized on first access, sidestepping Unity's Awake/Start
    /// ordering problems (a component can read another's LazyValue before its Start ran).
    /// <para>Lifted from RPG-master's pervasively-used <c>LazyValue&lt;T&gt;</c>.</para>
    /// </summary>
    public class LazyValue<T>
    {
        private T _value;
        private bool _initialized;
        private readonly Func<T> _initializer;

        public LazyValue(Func<T> initializer) =>
            _initializer = initializer ?? throw new ArgumentNullException(nameof(initializer));

        /// <summary>Gets (initializing on demand) or sets the value.</summary>
        public T Value
        {
            get
            {
                ForceInit();
                return _value;
            }
            set
            {
                _initialized = true;
                _value = value;
            }
        }

        public bool IsInitialized => _initialized;

        /// <summary>Force initialization now if it has not happened yet.</summary>
        public void ForceInit()
        {
            if (_initialized) return;
            _value = _initializer();
            _initialized = true;
        }

        public static implicit operator T(LazyValue<T> lazy) => lazy.Value;
    }
}
