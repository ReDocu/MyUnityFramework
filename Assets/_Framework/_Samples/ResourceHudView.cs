using Framework.Core;
using Framework.Economy;
using TMPro;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// One-line resource HUD: binds to the <see cref="ResourceStore"/> published on the
    /// <see cref="ServiceLocator"/> (retrying until the provider has enabled) and rewrites the
    /// label on every <see cref="ResourceStore.OnResourceChanged"/>.
    /// </summary>
    public sealed class ResourceHudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private ResourceType[] _types;

        private ResourceStore _store;

        /// <summary>The bound store, or <c>null</c> before the provider registers one.</summary>
        public ResourceStore Store => _store;

        private void OnEnable() => TryBind();

        private void OnDisable()
        {
            if (_store != null) _store.OnResourceChanged -= OnChanged;
            _store = null;
        }

        private void Update()
        {
            // Enable order is not guaranteed; keep retrying until the provider registered the store.
            if (_store == null) TryBind();
        }

        private void TryBind()
        {
            if (_store != null || !ServiceLocator.TryGet(out ResourceStore store)) return;

            _store = store;
            _store.OnResourceChanged += OnChanged;
            Refresh();
        }

        private void OnChanged(ResourceChange change) => Refresh();

        /// <summary>Rebuild the balance line from the bound store (public for verification).</summary>
        public void Refresh()
        {
            if (_text == null || _store == null || _types == null) return;

            var builder = new System.Text.StringBuilder();
            foreach (ResourceType type in _types)
            {
                if (type == null) continue;
                if (builder.Length > 0) builder.Append("    ");
                builder.Append(type.DisplayName).Append(": ").Append(_store.GetBalance(type));
            }

            _text.text = builder.ToString();
        }
    }
}
