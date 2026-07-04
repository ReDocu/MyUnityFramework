using System.Collections.Generic;
using Framework.Conditions;
using NUnit.Framework;
using UnityEngine;

namespace Framework.Tests.EditMode
{
    // ---- Condition (AND-of-ORs predicate logic) -----------------------------

    public class ConditionTests
    {
        /// <summary>
        /// Maps predicate name to a tri-state answer: <c>"True"</c> => true, <c>"False"</c> => false,
        /// anything else => null ("I don't recognize this predicate").
        /// </summary>
        private class TestEvaluator : IPredicateEvaluator
        {
            public bool? Evaluate(string predicate, string[] parameters)
            {
                switch (predicate)
                {
                    case "True": return true;
                    case "False": return false;
                    default: return null;
                }
            }
        }

        private static readonly IEnumerable<IPredicateEvaluator> Evaluators =
            new IPredicateEvaluator[] { new TestEvaluator() };

        // JsonUtility serializes the private [SerializeField] fields of Condition and its nested
        // [Serializable] private Disjunction/Predicate holders, so a plain `new Condition()` can be
        // authored from JSON exactly as it would be from the Unity inspector.
        private static Condition FromJson(string json)
        {
            var condition = new Condition();
            JsonUtility.FromJsonOverwrite(json, condition);
            return condition;
        }

        [Test]
        public void Predicate_True_Passes()
        {
            var condition = FromJson(
                "{\"_and\":[{\"_or\":[{\"_predicate\":\"True\",\"_parameters\":[],\"_negate\":false}]}]}");

            Assert.IsTrue(condition.Check(Evaluators));
        }

        [Test]
        public void Predicate_False_Fails()
        {
            var condition = FromJson(
                "{\"_and\":[{\"_or\":[{\"_predicate\":\"False\",\"_parameters\":[],\"_negate\":false}]}]}");

            Assert.IsFalse(condition.Check(Evaluators));
        }

        [Test]
        public void Negate_FlipsPolarity_OfTruePredicate()
        {
            var condition = FromJson(
                "{\"_and\":[{\"_or\":[{\"_predicate\":\"True\",\"_parameters\":[],\"_negate\":true}]}]}");

            Assert.IsFalse(condition.Check(Evaluators), "Negating a true predicate should fail.");
        }

        [Test]
        public void Negate_FlipsPolarity_OfFalsePredicate()
        {
            var condition = FromJson(
                "{\"_and\":[{\"_or\":[{\"_predicate\":\"False\",\"_parameters\":[],\"_negate\":true}]}]}");

            Assert.IsTrue(condition.Check(Evaluators), "Negating a false predicate should pass.");
        }

        [Test]
        public void UnknownPredicate_IsSkipped_ConditionPasses()
        {
            // No evaluator recognizes "Mystery" => Evaluate returns null => the predicate is skipped.
            var condition = FromJson(
                "{\"_and\":[{\"_or\":[{\"_predicate\":\"Mystery\",\"_parameters\":[],\"_negate\":false}]}]}");

            Assert.IsTrue(condition.Check(Evaluators),
                "An all-null (unrecognized) predicate is skipped, leaving the condition vacuously true.");
        }

        [Test]
        public void And_RequiresEveryDisjunctionToPass()
        {
            // Two separate disjunctions: True AND False => overall false.
            var oneFails = FromJson(
                "{\"_and\":[" +
                "{\"_or\":[{\"_predicate\":\"True\",\"_parameters\":[],\"_negate\":false}]}," +
                "{\"_or\":[{\"_predicate\":\"False\",\"_parameters\":[],\"_negate\":false}]}]}");
            Assert.IsFalse(oneFails.Check(Evaluators), "AND fails when any disjunction fails.");

            // True AND True => overall true.
            var allPass = FromJson(
                "{\"_and\":[" +
                "{\"_or\":[{\"_predicate\":\"True\",\"_parameters\":[],\"_negate\":false}]}," +
                "{\"_or\":[{\"_predicate\":\"True\",\"_parameters\":[],\"_negate\":false}]}]}");
            Assert.IsTrue(allPass.Check(Evaluators), "AND passes when every disjunction passes.");
        }

        [Test]
        public void Or_PassesWhenAnyPredicateInDisjunctionPasses()
        {
            // Single disjunction with [False OR True] => passes.
            var anyPasses = FromJson(
                "{\"_and\":[{\"_or\":[" +
                "{\"_predicate\":\"False\",\"_parameters\":[],\"_negate\":false}," +
                "{\"_predicate\":\"True\",\"_parameters\":[],\"_negate\":false}]}]}");
            Assert.IsTrue(anyPasses.Check(Evaluators), "OR passes when any predicate passes.");

            // Single disjunction with [False OR False] => fails.
            var nonePass = FromJson(
                "{\"_and\":[{\"_or\":[" +
                "{\"_predicate\":\"False\",\"_parameters\":[],\"_negate\":false}," +
                "{\"_predicate\":\"False\",\"_parameters\":[],\"_negate\":false}]}]}");
            Assert.IsFalse(nonePass.Check(Evaluators), "OR fails when every predicate fails.");
        }

        [Test]
        public void EmptyAnd_IsVacuouslyTrue()
        {
            var condition = FromJson("{\"_and\":[]}");

            Assert.IsTrue(condition.Check(Evaluators),
                "A condition with no disjunctions passes vacuously.");
        }

        [Test]
        public void DefaultCondition_WithNullAnd_IsVacuouslyTrue()
        {
            // A freshly constructed Condition (never authored) has a null _and array.
            var condition = new Condition();

            Assert.IsTrue(condition.Check(Evaluators),
                "An unset condition must not throw and passes vacuously.");
        }
    }
}
