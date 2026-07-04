using System;
using UnityEngine;

namespace Framework.Selection
{
    /// <summary>
    /// The selectable seam: something the <see cref="SelectionManager"/> can Select/Deselect,
    /// exposing its selected state, a <see cref="UnityEngine.Transform"/> for screen projection,
    /// and instance events for presentation. Merges urts' bare <c>ISelectable</c>
    /// (<c>IsSelected</c>/<c>Select</c>/<c>Deselect</c>) with RealTimeStrategy-master's presentation
    /// hooks (<c>Unit.onSelected</c>/<c>onDeselected</c> UnityEvents) modernized to C#
    /// <see cref="Action"/> events, plus the Transform accessor urts kept on the implementer.
    /// No URP/decal, no Owner, no networking — <see cref="SelectionManager"/> depends only on this.
    /// </summary>
    public interface ISelectable
    {
        /// <summary>True while this entity is part of the current selection.</summary>
        bool IsSelected { get; }

        /// <summary>Transform used for screen-space projection during marquee selection; null once destroyed.</summary>
        Transform Transform { get; }

        /// <summary>Mark as selected and raise <see cref="OnSelected"/>.</summary>
        void Select();

        /// <summary>Mark as deselected and raise <see cref="OnDeselected"/>.</summary>
        void Deselect();

        /// <summary>Raised when this becomes selected — presentation lives in listeners, not the manager.</summary>
        event Action OnSelected;

        /// <summary>Raised when this becomes deselected.</summary>
        event Action OnDeselected;
    }
}
