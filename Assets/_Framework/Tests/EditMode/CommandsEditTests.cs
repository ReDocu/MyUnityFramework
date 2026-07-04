using System;
using System.Collections.Generic;
using Framework.Commands;
using NUnit.Framework;
using UnityEngine;

namespace Framework.Tests.EditMode
{
    // Helpers at namespace scope.
    public class MockCommand : ICommand<string>
    {
        public int Executed;
        public bool CanExecute(CommandContext<string> context) => context.Target != null;
        public void Execute(CommandContext<string> context) => Executed++;
    }

    public class TestTurnAction : TurnActionBehaviour<string, int>
    {
        public override string ActionName => "Test";
        public override IReadOnlyList<int> GetValidPositions() => new List<int> { 1, 2, 3 };
        public override void Take(int target, Action onComplete) => ActionStart(onComplete);
        public void Finish() => ActionComplete();
    }

    public class TurnSystemTests
    {
        [Test]
        public void NextTurn_CyclesSides_AndAdvancesNumberPerRound()
        {
            var turns = new TurnSystem(2);
            int changed = 0;
            turns.TurnChanged += _ => changed++;

            Assert.AreEqual(1, turns.TurnNumber);
            Assert.AreEqual(0, turns.ActiveSide);
            Assert.IsTrue(turns.IsFirstSide);

            turns.NextTurn(); // -> side 1, still turn 1
            Assert.AreEqual(1, turns.ActiveSide);
            Assert.AreEqual(1, turns.TurnNumber);
            Assert.IsFalse(turns.IsFirstSide);

            turns.NextTurn(); // -> side 0, turn 2
            Assert.AreEqual(0, turns.ActiveSide);
            Assert.AreEqual(2, turns.TurnNumber);
            Assert.AreEqual(2, changed);
        }
    }

    public class ActionPointPoolTests
    {
        [Test]
        public void Spend_Reset_And_SetMax()
        {
            var pool = new ActionPointPool(3);
            Assert.AreEqual(3, pool.Current);

            Assert.IsTrue(pool.TrySpend(2));
            Assert.AreEqual(1, pool.Current);
            Assert.IsFalse(pool.TrySpend(2), "Cannot overspend.");
            Assert.IsTrue(pool.CanSpend(1));

            pool.Reset();
            Assert.AreEqual(3, pool.Current);

            pool.SetMax(5);
            Assert.AreEqual(5, pool.Max);
            Assert.AreEqual(5, pool.Current);
        }
    }

    public class CommandTests
    {
        [Test]
        public void ICommand_CanExecute_GatesOnContext()
        {
            var command = new MockCommand();
            Assert.IsFalse(command.CanExecute(new CommandContext<string>("src", Vector3.zero)));
            Assert.IsTrue(command.CanExecute(new CommandContext<string>("src", Vector3.zero, "target")));

            command.Execute(new CommandContext<string>("src", Vector3.zero, "target"));
            Assert.AreEqual(1, command.Executed);
        }
    }

    public class TurnActionTests
    {
        [Test]
        public void Lifecycle_StartCompleteInvokesCallbackAndEvents()
        {
            var go = new GameObject("action");
            var action = go.AddComponent<TestTurnAction>();
            action.Init("owner");

            Assert.AreEqual("owner", action.Owner);
            Assert.IsTrue(action.IsValidPosition(2));
            Assert.IsFalse(action.IsValidPosition(9));

            int started = 0, completed = 0, onComplete = 0;
            action.Started += () => started++;
            action.Completed += () => completed++;

            action.Take(1, () => onComplete++);
            Assert.IsTrue(action.IsActive);
            Assert.AreEqual(1, started);

            action.Finish();
            Assert.IsFalse(action.IsActive);
            Assert.AreEqual(1, completed);
            Assert.AreEqual(1, onComplete);

            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
