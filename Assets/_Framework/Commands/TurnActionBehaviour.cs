using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Framework.Commands
{
    /// <summary>
    /// MonoBehaviour base for concrete turn actions that need <c>Update</c>/<c>transform</c>
    /// (move, spin, shoot). Preserves the TBS <c>BaseAction</c> lifecycle — <see cref="ActionStart"/>
    /// stores the completion callback, <see cref="ActionComplete"/> invokes it then raises events —
    /// but with instance (not static) events and an injected owner (not <c>GetComponent&lt;Unit&gt;()</c>).
    /// </summary>
    public abstract class TurnActionBehaviour<TActor, TPosition> : MonoBehaviour, ITurnAction<TPosition>
    {
        public event Action Started;
        public event Action Completed;

        public TActor Owner { get; private set; }
        public bool IsActive { get; private set; }

        private Action _onComplete;

        public abstract string ActionName { get; }
        public virtual int PointCost => 1;

        /// <summary>Inject the owning actor (call once after adding the component).</summary>
        public void Init(TActor owner) => Owner = owner;

        public abstract IReadOnlyList<TPosition> GetValidPositions();

        public virtual bool IsValidPosition(TPosition position) => GetValidPositions().Contains(position);

        public abstract void Take(TPosition target, Action onComplete);

        protected void ActionStart(Action onComplete)
        {
            IsActive = true;
            _onComplete = onComplete;
            Started?.Invoke();
        }

        protected void ActionComplete()
        {
            IsActive = false;
            _onComplete?.Invoke();
            Completed?.Invoke();
        }
    }
}
