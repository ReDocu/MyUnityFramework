using System.Collections.Generic;
using UnityEngine;

namespace Framework.Conditions
{
    /// <summary>
    /// A serializable boolean expression over game state, evaluated as an AND-of-ORs: the condition
    /// passes only when <em>every</em> disjunction passes, and each disjunction passes when <em>any</em>
    /// of its predicates passes. Predicates are resolved against a set of <see cref="IPredicateEvaluator"/>s,
    /// so the same authored condition can query dialogue, inventory, stats, etc. without knowing about them.
    /// <para>
    /// Lifted from RPG-master's GameDev.tv <c>Condition</c> and moved out of <c>GameDevTV.Utils</c> into
    /// the standalone <c>Framework.Conditions</c> module. Modernized with null-safe guards so that an
    /// unset condition (null/empty <c>_and</c>) is vacuously true and an empty disjunction is vacuously
    /// true — the original threw a <see cref="System.NullReferenceException"/> on a null array and treated
    /// an empty disjunction as failing. The core per-predicate semantics are preserved exactly.
    /// </para>
    /// </summary>
    [System.Serializable]
    public class Condition
    {
        [SerializeField] private Disjunction[] _and;

        /// <summary>
        /// Returns <c>true</c> when every disjunction in <c>_and</c> passes against the given
        /// <paramref name="evaluators"/>. A null or empty set of disjunctions is vacuously <c>true</c>.
        /// </summary>
        public bool Check(IEnumerable<IPredicateEvaluator> evaluators)
        {
            if (_and == null) return true;

            foreach (Disjunction disjunction in _and)
            {
                if (!disjunction.Check(evaluators))
                {
                    return false;
                }
            }
            return true;
        }

        [System.Serializable]
        private class Disjunction
        {
            [SerializeField] private Predicate[] _or;

            public bool Check(IEnumerable<IPredicateEvaluator> evaluators)
            {
                if (_or == null || _or.Length == 0) return true;

                foreach (Predicate predicate in _or)
                {
                    if (predicate.Check(evaluators))
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        [System.Serializable]
        private class Predicate
        {
            [SerializeField] private string _predicate;
            [SerializeField] private string[] _parameters;
            [SerializeField] private bool _negate;

            public bool Check(IEnumerable<IPredicateEvaluator> evaluators)
            {
                foreach (var evaluator in evaluators)
                {
                    bool? result = evaluator.Evaluate(_predicate, _parameters);
                    if (result == null)
                    {
                        continue;
                    }

                    if (result == _negate) return false;
                }
                return true;
            }
        }
    }
}
