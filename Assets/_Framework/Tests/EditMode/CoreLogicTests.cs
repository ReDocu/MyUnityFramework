using System;
using System.Collections.Generic;
using Framework.Core;
using NUnit.Framework;
using UnityEngine;

namespace Framework.Tests.EditMode
{
    // ---- EventBus -----------------------------------------------------------

    public class EventBusTests
    {
        private struct Ping : IEvent { public int Value; }

        [TearDown]
        public void TearDown() => EventBusRegistry.ClearAllBuses();

        [Test]
        public void Raise_InvokesSubscriber_WithPayload()
        {
            int received = -1;
            EventBus<Ping>.Subscribe(e => received = e.Value);

            EventBus<Ping>.Raise(new Ping { Value = 42 });

            Assert.AreEqual(42, received);
        }

        [Test]
        public void Unsubscribe_StopsDelivery()
        {
            int calls = 0;
            Action<Ping> handler = _ => calls++;
            EventBus<Ping>.Subscribe(handler);
            EventBus<Ping>.Unsubscribe(handler);

            EventBus<Ping>.Raise(new Ping());

            Assert.AreEqual(0, calls);
        }

        [Test]
        public void Subscribe_IsDedupedAndClearRemovesAll()
        {
            int calls = 0;
            Action<Ping> handler = _ => calls++;
            EventBus<Ping>.Subscribe(handler);
            EventBus<Ping>.Subscribe(handler); // duplicate ignored

            EventBus<Ping>.Raise(new Ping());
            Assert.AreEqual(1, calls, "Duplicate subscription should be ignored.");

            EventBus<Ping>.Clear();
            EventBus<Ping>.Raise(new Ping());
            Assert.AreEqual(1, calls, "Clear should remove all subscribers.");
        }

        [Test]
        public void Handler_MayUnsubscribeDuringRaise_Safely()
        {
            int calls = 0;
            Action<Ping> self = null;
            self = _ => { calls++; EventBus<Ping>.Unsubscribe(self); };
            EventBus<Ping>.Subscribe(self);
            EventBus<Ping>.Subscribe(_ => calls++);

            Assert.DoesNotThrow(() => EventBus<Ping>.Raise(new Ping()));
            Assert.AreEqual(2, calls);
        }
    }

    // ---- ServiceLocator -----------------------------------------------------

    public class ServiceLocatorTests
    {
        private class Dummy { public int Id; }

        [TearDown]
        public void TearDown() => ServiceLocator.Clear();

        [Test]
        public void Register_Then_Get_ReturnsSameInstance()
        {
            var svc = new Dummy { Id = 7 };
            ServiceLocator.Register(svc);

            Assert.AreSame(svc, ServiceLocator.Get<Dummy>());
            Assert.IsTrue(ServiceLocator.IsRegistered<Dummy>());
        }

        [Test]
        public void TryGet_ReflectsRegistrationState()
        {
            Assert.IsFalse(ServiceLocator.TryGet<Dummy>(out _));

            var svc = new Dummy();
            ServiceLocator.Register(svc);
            Assert.IsTrue(ServiceLocator.TryGet<Dummy>(out var found));
            Assert.AreSame(svc, found);
        }

        [Test]
        public void Unregister_RemovesService()
        {
            ServiceLocator.Register(new Dummy());
            ServiceLocator.Unregister<Dummy>();

            Assert.IsFalse(ServiceLocator.IsRegistered<Dummy>());
        }

        [Test]
        public void UnregisterIf_RemovesOnlyTheRegisteredInstance()
        {
            var registered = new Dummy();
            ServiceLocator.Register(registered);

            ServiceLocator.UnregisterIf(new Dummy()); // a stale owner must not clear a replacement
            Assert.IsTrue(ServiceLocator.IsRegistered<Dummy>());

            ServiceLocator.UnregisterIf(registered);
            Assert.IsFalse(ServiceLocator.IsRegistered<Dummy>());
        }

        [Test]
        public void Get_Throws_WhenMissing()
        {
            Assert.Throws<InvalidOperationException>(() => ServiceLocator.Get<Dummy>());
        }

        [Test]
        public void Register_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => ServiceLocator.Register<Dummy>(null));
        }
    }

    // ---- StateMachine -------------------------------------------------------

    public class StateMachineTests
    {
        private class SpyState : IState
        {
            public int EnterCount, TickCount, ExitCount;
            public float LastDelta;
            public void Enter() => EnterCount++;
            public void Tick(float dt) { TickCount++; LastDelta = dt; }
            public void Exit() => ExitCount++;
        }

        [Test]
        public void ChangeState_EntersNewState()
        {
            var sm = new StateMachine();
            var a = new SpyState();

            sm.ChangeState(a);

            Assert.AreSame(a, sm.CurrentState);
            Assert.AreEqual(1, a.EnterCount);
        }

        [Test]
        public void ChangeState_ExitsPrevious_AndFiresEvent()
        {
            var sm = new StateMachine();
            var a = new SpyState();
            var b = new SpyState();
            IState from = null, to = null;
            sm.StateChanged += (f, t) => { from = f; to = t; };

            sm.ChangeState(a);
            sm.ChangeState(b);

            Assert.AreEqual(1, a.ExitCount);
            Assert.AreEqual(1, b.EnterCount);
            Assert.AreSame(a, from);
            Assert.AreSame(b, to);
        }

        [Test]
        public void ChangeState_ToSameState_IsNoOp()
        {
            var sm = new StateMachine();
            var a = new SpyState();

            sm.ChangeState(a);
            sm.ChangeState(a);

            Assert.AreEqual(1, a.EnterCount);
            Assert.AreEqual(0, a.ExitCount);
        }

        [Test]
        public void Tick_ForwardsToCurrentState()
        {
            var sm = new StateMachine();
            var a = new SpyState();
            sm.ChangeState(a);

            sm.Tick(0.25f);

            Assert.AreEqual(1, a.TickCount);
            Assert.AreEqual(0.25f, a.LastDelta, 1e-5f);
        }

        [Test]
        public void Stop_ExitsAndClearsCurrent()
        {
            var sm = new StateMachine();
            var a = new SpyState();
            sm.ChangeState(a);

            sm.Stop();

            Assert.AreEqual(1, a.ExitCount);
            Assert.IsNull(sm.CurrentState);
        }
    }

    // ---- LazyValue ----------------------------------------------------------

    public class LazyValueTests
    {
        [Test]
        public void Initializer_RunsOnce_OnFirstAccess()
        {
            int inits = 0;
            var lazy = new LazyValue<int>(() => { inits++; return 5; });

            Assert.IsFalse(lazy.IsInitialized);
            Assert.AreEqual(5, lazy.Value);
            Assert.AreEqual(5, lazy.Value);
            Assert.AreEqual(1, inits);
            Assert.IsTrue(lazy.IsInitialized);
        }

        [Test]
        public void Set_OverridesValue_WithoutRunningInitializer()
        {
            int inits = 0;
            var lazy = new LazyValue<int>(() => { inits++; return 5; });

            lazy.Value = 99;

            Assert.AreEqual(99, lazy.Value);
            Assert.AreEqual(0, inits);
        }

        [Test]
        public void ImplicitConversion_ReturnsValue()
        {
            var lazy = new LazyValue<int>(() => 11);
            int v = lazy;
            Assert.AreEqual(11, v);
        }
    }

    // ---- CountdownTimer -----------------------------------------------------

    public class CountdownTimerTests
    {
        [Test]
        public void Tick_FinishesAndFiresOnce()
        {
            var timer = new CountdownTimer();
            int finished = 0;
            timer.Finished += () => finished++;
            timer.Start(1f);

            Assert.IsFalse(timer.Tick(0.5f));
            Assert.AreEqual(0.5f, timer.Progress, 1e-4f);
            Assert.IsTrue(timer.Tick(0.5f), "Tick should return true on the frame it finishes.");
            Assert.IsFalse(timer.Tick(0.5f), "Further ticks after finish do nothing.");

            Assert.AreEqual(1, finished);
            Assert.IsTrue(timer.IsFinished);
            Assert.AreEqual(1f, timer.Progress, 1e-4f);
        }

        [Test]
        public void Start_WithZeroDuration_FinishesImmediately()
        {
            var timer = new CountdownTimer();
            int finished = 0;
            timer.Finished += () => finished++;

            timer.Start(0f);

            Assert.AreEqual(1, finished);
            Assert.IsFalse(timer.IsRunning);
            Assert.IsTrue(timer.IsFinished);
        }
    }

    // ---- PriorityQueue ------------------------------------------------------

    public class PriorityQueueTests
    {
        [Test]
        public void Dequeue_ReturnsSmallestPriorityFirst()
        {
            var pq = new PriorityQueue<string, int>();
            pq.Enqueue("mid", 5);
            pq.Enqueue("low", 1);
            pq.Enqueue("high", 9);

            Assert.AreEqual("low", pq.Peek());
            Assert.AreEqual("low", pq.Dequeue());
            Assert.AreEqual("mid", pq.Dequeue());
            Assert.AreEqual("high", pq.Dequeue());
            Assert.AreEqual(0, pq.Count);
        }

        [Test]
        public void TryDequeue_OnEmpty_ReturnsFalse()
        {
            var pq = new PriorityQueue<int, int>();
            Assert.IsFalse(pq.TryDequeue(out _));
        }

        [Test]
        public void Dequeue_OnEmpty_Throws()
        {
            var pq = new PriorityQueue<int, int>();
            Assert.Throws<InvalidOperationException>(() => pq.Dequeue());
        }

        [Test]
        public void CustomComparer_ReversesOrder()
        {
            var pq = new PriorityQueue<string, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));
            pq.Enqueue("low", 1);
            pq.Enqueue("high", 9);

            Assert.AreEqual("high", pq.Dequeue());
        }
    }

    // ---- TransformExtensions (edit-mode safe: uses Immediate) ---------------

    public class TransformExtensionsTests
    {
        [Test]
        public void DestroyChildrenImmediate_RemovesAllChildren()
        {
            var parent = new GameObject("parent");
            for (int i = 0; i < 3; i++)
                new GameObject("child").transform.SetParent(parent.transform);

            Assert.AreEqual(3, parent.transform.childCount);
            parent.transform.DestroyChildrenImmediate();
            Assert.AreEqual(0, parent.transform.childCount);

            UnityEngine.Object.DestroyImmediate(parent);
        }

        [Test]
        public void ResetLocal_RestoresIdentityTransform()
        {
            var go = new GameObject("go");
            go.transform.localPosition = new Vector3(1, 2, 3);
            go.transform.localRotation = Quaternion.Euler(10, 20, 30);
            go.transform.localScale = new Vector3(2, 2, 2);

            go.transform.ResetLocal();

            Assert.AreEqual(Vector3.zero, go.transform.localPosition);
            Assert.AreEqual(Quaternion.identity, go.transform.localRotation);
            Assert.AreEqual(Vector3.one, go.transform.localScale);

            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void SetPosition_UpdatesOnlySpecifiedComponents()
        {
            var go = new GameObject("go");
            go.transform.position = new Vector3(1, 2, 3);

            go.transform.SetPosition(x: 5f);

            Assert.AreEqual(new Vector3(5, 2, 3), go.transform.position);

            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
