using System.Collections.Generic;
using System.Reflection;
using Framework.Core;
using Framework.Selection;
using NUnit.Framework;
using UnityEngine;

namespace Framework.Tests.EditMode
{
    // ---- SelectionBox (pure math) ------------------------------------------

    public class SelectionBoxTests
    {
        [Test]
        public void FromCorners_NormalizesEveryDragDirection_ToSamePositiveRect()
        {
            // Expected rect: xMin=10, yMin=20, width=30, height=40.
            var downRight = SelectionBox.FromCorners(new Vector2(10, 20), new Vector2(40, 60));
            var upLeft = SelectionBox.FromCorners(new Vector2(40, 60), new Vector2(10, 20));
            var upRight = SelectionBox.FromCorners(new Vector2(10, 60), new Vector2(40, 20));
            var downLeft = SelectionBox.FromCorners(new Vector2(40, 20), new Vector2(10, 60));

            foreach (var rect in new[] { downRight, upLeft, upRight, downLeft })
            {
                Assert.AreEqual(10f, rect.x, 1e-4f);
                Assert.AreEqual(20f, rect.y, 1e-4f);
                Assert.AreEqual(30f, rect.width, 1e-4f);
                Assert.AreEqual(40f, rect.height, 1e-4f);
            }
        }

        [Test]
        public void Contains_IsInclusiveMin_ExclusiveMax()
        {
            var rect = new Rect(0f, 0f, 10f, 10f);

            Assert.IsTrue(SelectionBox.Contains(rect, new Vector2(0f, 0f)), "min corner is inside");
            Assert.IsFalse(SelectionBox.Contains(rect, new Vector2(10f, 10f)), "max corner is outside");
            Assert.IsTrue(SelectionBox.Contains(rect, new Vector2(5f, 5f)), "interior is inside");
            Assert.IsFalse(SelectionBox.Contains(rect, new Vector2(-1f, 5f)), "left of rect is outside");
            Assert.IsFalse(SelectionBox.Contains(rect, new Vector2(11f, 5f)), "right of rect is outside");
        }

        [Test]
        public void GetContained_ReturnsExactInsideIndices_AndClearsResults()
        {
            var rect = new Rect(0f, 0f, 10f, 10f);
            var points = new List<Vector2>
            {
                new Vector2(5f, 5f),    // 0 inside
                new Vector2(-1f, -1f),  // 1 outside
                new Vector2(9.9f, 9.9f),// 2 inside
                new Vector2(10f, 10f),  // 3 outside (exclusive max)
                new Vector2(0f, 0f),    // 4 inside (inclusive min)
            };
            var results = new List<int> { 99 }; // pre-populated to prove GetContained clears first.

            SelectionBox.GetContained(rect, points, results);

            CollectionAssert.AreEqual(new[] { 0, 2, 4 }, results);
        }
    }

    // ---- SelectableEntity ---------------------------------------------------

    public class SelectableEntityTests
    {
        private static readonly FieldInfo VisualField =
            typeof(SelectableEntity).GetField("_selectionVisual", BindingFlags.Instance | BindingFlags.NonPublic);

        [Test]
        public void SelectDeselect_TogglesState_Visual_AndFiresEventsOnce()
        {
            var go = new GameObject("selectable");
            var entity = go.AddComponent<SelectableEntity>();
            var visual = new GameObject("visual");
            visual.SetActive(false);
            VisualField.SetValue(entity, visual);

            int selected = 0, deselected = 0;
            entity.OnSelected += () => selected++;
            entity.OnDeselected += () => deselected++;

            entity.Select();
            Assert.IsTrue(entity.IsSelected);
            Assert.IsTrue(visual.activeSelf);
            Assert.AreEqual(1, selected);

            entity.Select(); // idempotent — should not re-fire
            Assert.AreEqual(1, selected);

            entity.Deselect();
            Assert.IsFalse(entity.IsSelected);
            Assert.IsFalse(visual.activeSelf);
            Assert.AreEqual(1, deselected);

            UnityEngine.Object.DestroyImmediate(visual);
            UnityEngine.Object.DestroyImmediate(go);
        }
    }

    // ---- SelectionManager ---------------------------------------------------

    public class SelectionManagerTests
    {
        private readonly List<GameObject> _spawned = new();

        [TearDown]
        public void TearDown()
        {
            foreach (var go in _spawned)
                if (go != null) UnityEngine.Object.DestroyImmediate(go);
            _spawned.Clear();
            ServiceLocator.Clear();
        }

        private SelectionManager NewManager()
        {
            var go = new GameObject("manager");
            _spawned.Add(go);
            return go.AddComponent<SelectionManager>();
        }

        private SelectableEntity NewEntity(string name)
        {
            var go = new GameObject(name);
            _spawned.Add(go);
            return go.AddComponent<SelectableEntity>();
        }

        [Test]
        public void Select_AdditiveReplaceAndDeselect_MaintainsListAndRaisesOncePerMutation()
        {
            var manager = NewManager();
            var a = NewEntity("a");
            var b = NewEntity("b");
            var c = NewEntity("c");

            int raises = 0;
            int lastCount = -1;
            manager.OnSelectionChanged += list => { raises++; lastCount = list.Count; };

            manager.Select(a);
            Assert.AreEqual(1, raises);
            Assert.AreEqual(1, lastCount);
            CollectionAssert.AreEquivalent(new ISelectable[] { a }, manager.Selected);

            manager.Select(b, additive: true);
            Assert.AreEqual(2, raises);
            Assert.AreEqual(2, lastCount);
            CollectionAssert.AreEquivalent(new ISelectable[] { a, b }, manager.Selected);

            manager.Select(c, additive: false); // replaces
            Assert.AreEqual(3, raises);
            Assert.AreEqual(1, lastCount);
            CollectionAssert.AreEquivalent(new ISelectable[] { c }, manager.Selected);
            Assert.IsFalse(a.IsSelected);
            Assert.IsFalse(b.IsSelected);
            Assert.IsTrue(c.IsSelected);

            manager.Deselect(c);
            Assert.AreEqual(4, raises);
            Assert.AreEqual(0, lastCount);
            Assert.AreEqual(0, manager.Selected.Count);
            Assert.IsFalse(c.IsSelected);
        }

        [Test]
        public void Select_IsBlocked_WhenCanSelectReturnsFalse()
        {
            var manager = NewManager();
            var a = NewEntity("a");
            manager.CanSelect = _ => false;

            int raises = 0;
            manager.OnSelectionChanged += _ => raises++;

            manager.Select(a);

            Assert.AreEqual(0, manager.Selected.Count);
            Assert.IsFalse(a.IsSelected);
            Assert.AreEqual(0, raises);
        }

        [Test]
        public void ClearSelection_EmptiesAndDeselectsAll()
        {
            var manager = NewManager();
            var a = NewEntity("a");
            var b = NewEntity("b");
            manager.Select(a);
            manager.Select(b, additive: true);

            manager.ClearSelection();

            Assert.AreEqual(0, manager.Selected.Count);
            Assert.IsFalse(a.IsSelected);
            Assert.IsFalse(b.IsSelected);
        }

        [Test]
        public void IssueCommand_FansContextToEachSelectedReceiver_Once()
        {
            var manager = NewManager();
            var e1 = NewEntityWithReceiver(out var r1);
            var e2 = NewEntityWithReceiver(out var r2);

            manager.Select(e1);
            manager.Select(e2, additive: true);

            var worldPoint = new Vector3(3f, 4f, 5f);
            manager.IssueCommand(new SelectionCommandContext(worldPoint, button: 2, index: 7));

            Assert.AreEqual(1, r1.Calls);
            Assert.AreEqual(1, r2.Calls);
            Assert.AreEqual(worldPoint, r1.LastWorldPoint);
            Assert.AreEqual(worldPoint, r2.LastWorldPoint);
            Assert.AreEqual(2, r1.LastButton);
        }

        private SelectableEntity NewEntityWithReceiver(out StubCommandReceiver receiver)
        {
            var go = new GameObject("selectable+receiver");
            _spawned.Add(go);
            var entity = go.AddComponent<SelectableEntity>();
            receiver = go.AddComponent<StubCommandReceiver>();
            return entity;
        }
    }

    // ---- Test doubles -------------------------------------------------------

    public class StubCommandReceiver : MonoBehaviour, ISelectionCommandReceiver
    {
        public int Calls;
        public Vector3 LastWorldPoint;
        public int LastButton;

        public void ReceiveCommand(SelectionCommandContext context)
        {
            Calls++;
            LastWorldPoint = context.WorldPoint;
            LastButton = context.Button;
        }
    }
}
