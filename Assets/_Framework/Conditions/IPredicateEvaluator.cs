namespace Framework.Conditions
{
    /// <summary>
    /// THE extensibility seam of the conditions layer: an object that can answer a named,
    /// parameterized predicate about game state. Returns a tri-state <see cref="System.Nullable{T}"/>
    /// of <see cref="bool"/> where <c>true</c>/<c>false</c> is a definitive answer and <c>null</c>
    /// means "I don't recognize this predicate" — letting a <see cref="Condition"/> poll many
    /// evaluators and simply skip the ones that don't understand a given predicate.
    /// <para>
    /// Lifted from RPG-master's GameDev.tv <c>IPredicateEvaluator</c> and extracted into its own
    /// <c>Framework.Conditions</c> module so that Dialogue, Inventory, Stats, and future systems can
    /// each implement predicates without back-depending on Dialogue (integration-review decision).
    /// </para>
    /// </summary>
    public interface IPredicateEvaluator
    {
        /// <summary>
        /// Evaluates a single named predicate. Return <c>true</c>/<c>false</c> for a recognized
        /// predicate, or <c>null</c> if this evaluator does not handle <paramref name="predicate"/>.
        /// </summary>
        /// <param name="predicate">The predicate identifier (e.g. <c>"HasQuest"</c>).</param>
        /// <param name="parameters">Optional arguments to the predicate (e.g. a quest id).</param>
        bool? Evaluate(string predicate, string[] parameters);
    }
}
