using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Framework.Core;
using Framework.Selection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    public class SelectionPlayTests
    {
        private static readonly FieldInfo VisualField =
            typeof(SelectableEntity).GetField("_selectionVisual", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo CameraField =
            typeof(SelectionInputController).GetField("_camera", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo MaskField =
            typeof(SelectionInputController).GetField("_selectableMask", BindingFlags.Instance | BindingFlags.NonPublic);

        private readonly List<GameObject> _spawned = new();

        [TearDown]
        public void TearDown()
        {
            foreach (var go in _spawned)
                if (go != null) UnityEngine.Object.DestroyImmediate(go);
            _spawned.Clear();
            ServiceLocator.Clear();
        }

        private UnityEngine.Camera NewCamera(Vector3 pos)
        {
            var go = new GameObject("cam");
            _spawned.Add(go);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.identity; // looks down +Z
            return go.AddComponent<UnityEngine.Camera>();
        }

        private SelectionManager NewManager()
        {
            var go = new GameObject("manager");
            _spawned.Add(go);
            return go.AddComponent<SelectionManager>();
        }

        private SelectableEntity NewSelectable(string name, Vector3 pos)
        {
            var go = new GameObject(name);
            _spawned.Add(go);
            go.transform.position = pos;
            go.AddComponent<BoxCollider>();
            var visual = new GameObject(name + "_visual");
            visual.transform.SetParent(go.transform);
            visual.SetActive(false);
            var entity = go.AddComponent<SelectableEntity>();
            VisualField.SetValue(entity, visual);
            return entity;
        }

        private SelectionInputController NewController(UnityEngine.Camera cam)
        {
            var go = new GameObject("controller");
            _spawned.Add(go);
            var controller = go.AddComponent<SelectionInputController>();
            CameraField.SetValue(controller, cam);
            MaskField.SetValue(controller, (LayerMask)(~0)); // raycast every layer
            return controller;
        }

        private static GameObject VisualOf(SelectableEntity entity) => (GameObject)VisualField.GetValue(entity);

        [UnityTest]
        public IEnumerator TrySelectAtPoint_ResolvesISelectableViaGetComponent_AndSelects()
        {
            var cam = NewCamera(new Vector3(0f, 0f, -10f));
            var manager = NewManager();
            var entity = NewSelectable("unit", Vector3.zero);
            var controller = NewController(cam);
            yield return null; // Awake registers the manager, OnEnable registers the selectable

            Vector3 screen = cam.WorldToScreenPoint(entity.transform.position);
            Assert.Greater(screen.z, 0f, "target must be in front of the camera");

            bool result = controller.TrySelectAtPoint(new Vector2(screen.x, screen.y), additive: false);

            Assert.IsTrue(result, "raycast should have resolved an ISelectable via GetComponent");
            Assert.IsTrue(manager.Selected.Contains(entity));
            Assert.IsTrue(entity.IsSelected);
            Assert.IsTrue(VisualOf(entity).activeSelf, "selection visual should be active");
        }

        [UnityTest]
        public IEnumerator TrySelectAtPoint_Additive_SelectsBoth_AndRaisesTwice()
        {
            var cam = NewCamera(new Vector3(0f, 0f, -10f));
            var manager = NewManager();
            var a = NewSelectable("a", new Vector3(-2f, 0f, 0f));
            var b = NewSelectable("b", new Vector3(2f, 0f, 0f));
            var controller = NewController(cam);
            yield return null;

            int raises = 0;
            manager.OnSelectionChanged += _ => raises++;

            Vector3 sa = cam.WorldToScreenPoint(a.transform.position);
            Vector3 sb = cam.WorldToScreenPoint(b.transform.position);

            Assert.IsTrue(controller.TrySelectAtPoint(new Vector2(sa.x, sa.y), additive: false));
            Assert.IsTrue(controller.TrySelectAtPoint(new Vector2(sb.x, sb.y), additive: true));

            Assert.IsTrue(a.IsSelected);
            Assert.IsTrue(b.IsSelected);
            Assert.AreEqual(2, manager.Selected.Count);
            Assert.AreEqual(2, raises);
        }

        [UnityTest]
        public IEnumerator MarqueeDrag_SelectsVisible_AndExcludesBehindCamera()
        {
            var cam = NewCamera(new Vector3(0f, 0f, -10f));
            var manager = NewManager();
            var a = NewSelectable("a", new Vector3(-2f, 0f, 0f));
            var b = NewSelectable("b", new Vector3(2f, 0f, 0f));
            var behind = NewSelectable("behind", new Vector3(0f, 0f, -20f)); // behind the camera
            var controller = NewController(cam);
            yield return null;

            Vector3 sa = cam.WorldToScreenPoint(a.transform.position);
            Vector3 sb = cam.WorldToScreenPoint(b.transform.position);
            Vector3 sBehind = cam.WorldToScreenPoint(behind.transform.position);
            Assert.LessOrEqual(sBehind.z, 0f, "the behind-camera unit must project with z <= 0");

            var min = new Vector2(Mathf.Min(sa.x, sb.x) - 20f, Mathf.Min(sa.y, sb.y) - 20f);
            var max = new Vector2(Mathf.Max(sa.x, sb.x) + 20f, Mathf.Max(sa.y, sb.y) + 20f);

            controller.BeginDrag(min);
            controller.UpdateDrag(max);
            controller.EndDrag(max, additive: false);

            Assert.AreEqual(2, manager.Selected.Count, "only the two visible units should be selected");
            Assert.IsTrue(a.IsSelected);
            Assert.IsTrue(b.IsSelected);
            Assert.IsFalse(behind.IsSelected, "the behind-camera unit must be excluded");
        }

        [UnityTest]
        public IEnumerator DestroyingSelectedEntity_PrunesFromSelection_AndRaises()
        {
            var cam = NewCamera(new Vector3(0f, 0f, -10f));
            var manager = NewManager();
            var entity = NewSelectable("unit", Vector3.zero);
            yield return null;

            manager.Select(entity);
            Assert.AreEqual(1, manager.Selected.Count);

            int raises = 0;
            manager.OnSelectionChanged += _ => raises++;

            UnityEngine.Object.Destroy(entity.gameObject);
            yield return null; // OnDisable prunes the destroyed entity

            Assert.AreEqual(0, manager.Selected.Count);
            Assert.AreEqual(1, raises);
        }
    }
}
