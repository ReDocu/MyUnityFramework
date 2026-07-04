using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Framework.Conditions;
using Framework.Dialogue;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Framework.Tests.EditMode
{
    // Shared reflection authoring for the runtime Dialogue types (there is no editor authoring in tests,
    // and the editor-only #if UNITY_EDITOR setters must not be relied on for player-buildable style).
    internal static class DlgAuthor
    {
        public static void SetProp(object o, string prop, object val) =>
            o.GetType().GetProperty(prop).GetSetMethod(true).Invoke(o, new[] { val });

        public static void SetField(object o, string field, object val) =>
            o.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(o, val);

        public static DialogueNode Node(string name, bool player, Condition condition = null)
        {
            var n = ScriptableObject.CreateInstance<DialogueNode>();
            n.name = name;
            SetProp(n, "IsPlayerSpeaking", player);
            if (condition != null) SetField(n, "_condition", condition);
            return n;
        }

        public static void Children(DialogueNode n, params string[] ids) =>
            SetField(n, "_children", new List<string>(ids));

        public static Framework.Dialogue.Dialogue Graph(params DialogueNode[] nodes)
        {
            var d = ScriptableObject.CreateInstance<Framework.Dialogue.Dialogue>();
            SetField(d, "_nodes", new List<DialogueNode>(nodes));
            d.OnAfterDeserialize();
            return d;
        }

        public static Condition Gate(string predicate)
        {
            var c = new Condition();
            JsonUtility.FromJsonOverwrite(
                "{\"_and\":[{\"_or\":[{\"_predicate\":\"" + predicate + "\",\"_parameters\":[],\"_negate\":false}]}]}",
                c);
            return c;
        }
    }

    // ---- Dialogue graph traversal + node condition gating -------------------

    public class DialogueTraversalTests
    {
        private class StubEvaluator : IPredicateEvaluator
        {
            public bool? Answer;
            public bool? Evaluate(string predicate, string[] parameters) =>
                predicate == "Gate" ? Answer : null;
        }

        [Test]
        public void Traversal_RootChildren_AndSpeakerPartition()
        {
            var root = DlgAuthor.Node("root", player: false);
            var playerChoice = DlgAuthor.Node("p1", player: true);
            var aiReply = DlgAuthor.Node("a1", player: false);
            DlgAuthor.Children(root, "p1", "a1");
            var dialogue = DlgAuthor.Graph(root, playerChoice, aiReply);

            Assert.AreEqual(root, dialogue.GetRootNode());
            CollectionAssert.AreEquivalent(new[] { root, playerChoice, aiReply }, dialogue.GetAllNodes().ToArray());
            CollectionAssert.AreEquivalent(new[] { playerChoice, aiReply }, dialogue.GetAllChildren(root).ToArray());
            CollectionAssert.AreEquivalent(new[] { playerChoice }, dialogue.GetPlayerChildren(root).ToArray());
            CollectionAssert.AreEquivalent(new[] { aiReply }, dialogue.GetAIChildren(root).ToArray());

            UnityEngine.Object.DestroyImmediate(dialogue);
            UnityEngine.Object.DestroyImmediate(root);
            UnityEngine.Object.DestroyImmediate(playerChoice);
            UnityEngine.Object.DestroyImmediate(aiReply);
        }

        [Test]
        public void GetRootNode_IsNull_WhenGraphEmpty()
        {
            var dialogue = ScriptableObject.CreateInstance<Framework.Dialogue.Dialogue>();
            Assert.IsNull(dialogue.GetRootNode());
            UnityEngine.Object.DestroyImmediate(dialogue);
        }

        [Test]
        public void CheckCondition_TrueWhenUnset_AndGatesWhenPopulated()
        {
            var open = ScriptableObject.CreateInstance<DialogueNode>();
            Assert.IsTrue(open.CheckCondition(System.Array.Empty<IPredicateEvaluator>()),
                "A node with no condition is offered for any evaluator set.");

            var gated = DlgAuthor.Node("g", player: true, condition: DlgAuthor.Gate("Gate"));
            var closed = new IPredicateEvaluator[] { new StubEvaluator { Answer = false } };
            var opened = new IPredicateEvaluator[] { new StubEvaluator { Answer = true } };

            Assert.IsFalse(gated.CheckCondition(closed), "Gate predicate false vetoes the node.");
            Assert.IsTrue(gated.CheckCondition(opened), "Gate predicate true offers the node.");

            UnityEngine.Object.DestroyImmediate(open);
            UnityEngine.Object.DestroyImmediate(gated);
        }
    }

    // ---- Quest data asset + QuestStatus JToken round-trip ------------------

    public class QuestDataTests
    {
        private static Quest BuildQuest(string name, string json)
        {
            var quest = ScriptableObject.CreateInstance<Quest>();
            quest.name = name;
            JsonUtility.FromJsonOverwrite(json, quest);
            return quest;
        }

        [Test]
        public void Quest_ObjectivesAndRewards_AreQueryable()
        {
            var quest = BuildQuest("Q",
                "{\"_objectives\":[{\"reference\":\"a\",\"description\":\"first\"},{\"reference\":\"b\"}]," +
                "\"_rewards\":[{\"number\":3},{\"number\":1}]}");

            Assert.AreEqual(2, quest.GetObjectiveCount());
            Assert.AreEqual(2, quest.GetObjectives().Count());
            Assert.IsTrue(quest.HasObjective("a"));
            Assert.IsFalse(quest.HasObjective("missing"));
            Assert.AreEqual(2, quest.GetRewards().Count());
            Assert.AreEqual(3, quest.GetRewards().First().number);
            Assert.AreEqual("Q", quest.GetTitle());

            UnityEngine.Object.DestroyImmediate(quest);
        }

        [Test]
        public void QuestStatus_JTokenRoundTrip_PreservesCompletedObjectives()
        {
            var quest = BuildQuest("TmpQuest",
                "{\"_objectives\":[{\"reference\":\"a\"},{\"reference\":\"b\"}]}");

            var status = new QuestStatus(quest);
            status.CompleteObjective("a");
            JToken token = status.CaptureState();

            Assert.AreEqual("TmpQuest", (string)token["questName"]);

            // Restore: GetByName cannot resolve an in-memory (non-Resources) quest, so reflection-inject
            // it to exercise the resolution-dependent members hermetically (see risks note).
            var restored = new QuestStatus(token);
            Assert.AreEqual(1, restored.GetCompletedCount());
            Assert.IsTrue(restored.IsObjectiveComplete("a"));
            Assert.IsFalse(restored.IsObjectiveComplete("b"));

            typeof(QuestStatus).GetField("_quest", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(restored, quest);
            Assert.AreEqual(quest, restored.GetQuest());
            Assert.IsFalse(restored.IsComplete(), "b is still incomplete.");

            UnityEngine.Object.DestroyImmediate(quest);
        }
    }

    // ---- QuestList logic without the play loop ------------------------------

    public class QuestListLogicTests
    {
        private static Quest SingleObjectiveQuest(string name = "Q", string objective = "o1")
        {
            var quest = ScriptableObject.CreateInstance<Quest>();
            quest.name = name;
            JsonUtility.FromJsonOverwrite("{\"_objectives\":[{\"reference\":\"" + objective + "\"}]}", quest);
            return quest;
        }

        [Test]
        public void AddQuest_IsIdempotent_AndFiresOnUpdatedOnce()
        {
            var quest = SingleObjectiveQuest();
            var go = new GameObject("questlog");
            var list = go.AddComponent<QuestList>();

            int updates = 0;
            list.OnUpdated += () => updates++;

            list.AddQuest(quest);
            list.AddQuest(quest); // duplicate ignored

            Assert.AreEqual(1, list.GetStatuses().Count());
            Assert.AreEqual(1, updates);
            Assert.IsTrue(list.HasQuest(quest));

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(quest);
        }

        [Test]
        public void CompleteObjective_CompletesQuest_AndFiresOnQuestCompleted()
        {
            var quest = SingleObjectiveQuest();
            var go = new GameObject("questlog");
            var list = go.AddComponent<QuestList>();
            list.AddQuest(quest);

            Quest completed = null;
            list.OnQuestCompleted += q => completed = q;

            list.CompleteObjective(quest, "o1");

            Assert.AreEqual(quest, completed);
            Assert.IsTrue(list.GetStatuses().First().IsComplete());

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(quest);
        }

        [Test]
        public void Evaluate_CompletedQuest_DoesNotThrow_WhenQuestNeverAdded()
        {
            var go = new GameObject("questlog");
            var list = go.AddComponent<QuestList>();

            // Regression: the original dereferenced a null QuestStatus here (NRE). Must be a clean false.
            bool? result = null;
            Assert.DoesNotThrow(() => result = list.Evaluate("CompletedQuest", new[] { "NeverAdded" }));
            Assert.IsFalse(result == true);
            Assert.IsNull(list.Evaluate("UnknownPredicate", new[] { "x" }));

            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void QuestList_ISaveable_JTokenRoundTrip_PreservesStatuses()
        {
            var quest = ScriptableObject.CreateInstance<Quest>();
            quest.name = "SaveQ";
            JsonUtility.FromJsonOverwrite("{\"_objectives\":[{\"reference\":\"o1\"},{\"reference\":\"o2\"}]}", quest);

            var go = new GameObject("questlog");
            var list = go.AddComponent<QuestList>();
            list.AddQuest(quest);
            list.CompleteObjective(quest, "o1");

            JToken state = list.CaptureState();
            Assert.IsInstanceOf<JArray>(state);

            var freshGo = new GameObject("questlog2");
            var fresh = freshGo.AddComponent<QuestList>();
            fresh.RestoreState(state);

            Assert.AreEqual(1, fresh.GetStatuses().Count());
            var restored = fresh.GetStatuses().First();
            Assert.AreEqual(1, restored.GetCompletedCount());
            Assert.IsTrue(restored.IsObjectiveComplete("o1"));
            Assert.IsFalse(restored.IsObjectiveComplete("o2"));

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(freshGo);
            UnityEngine.Object.DestroyImmediate(quest);
        }
    }

    // ---- GetByName-dependent paths (require a Resources-backed Quest asset) --

    public class QuestListResourcesTests
    {
        private const string ParentFolder = "Assets/_Framework/Tests/EditMode";
        private const string TempFolderName = "__DialogueTempResources";
        private const string TempRoot = ParentFolder + "/" + TempFolderName;
        private const string ResourcesRoot = TempRoot + "/Resources";
        private const string QuestName = "EvalFixtureQuest";
        private const string QuestAssetPath = ResourcesRoot + "/" + QuestName + ".asset";

        [OneTimeSetUp]
        public void CreateResourcesFixture()
        {
            if (!AssetDatabase.IsValidFolder(TempRoot))
                AssetDatabase.CreateFolder(ParentFolder, TempFolderName);
            if (!AssetDatabase.IsValidFolder(ResourcesRoot))
                AssetDatabase.CreateFolder(TempRoot, "Resources");

            var quest = ScriptableObject.CreateInstance<Quest>();
            JsonUtility.FromJsonOverwrite("{\"_objectives\":[{\"reference\":\"o1\"}]}", quest);
            AssetDatabase.CreateAsset(quest, QuestAssetPath);
            AssetDatabase.SaveAssets();
        }

        [OneTimeTearDown]
        public void DeleteResourcesFixture()
        {
            AssetDatabase.DeleteAsset(TempRoot);
        }

        [Test]
        public void Evaluate_HasQuest_TrueAfterAdd()
        {
            Quest quest = Quest.GetByName(QuestName);
            Assert.IsNotNull(quest, "Fixture quest must be resolvable from a Resources folder.");

            var go = new GameObject("questlog");
            var list = go.AddComponent<QuestList>();
            list.AddQuest(quest);

            Assert.IsTrue(list.Evaluate("HasQuest", new[] { QuestName }) == true);
            Assert.IsTrue(list.Evaluate("HasQuest", new[] { "MissingQuest" }) == false);

            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void QuestStatus_Restore_ResolvesQuest_ViaGetByName()
        {
            Quest quest = Quest.GetByName(QuestName);
            var status = new QuestStatus(quest);
            status.CompleteObjective("o1");

            var restored = new QuestStatus(status.CaptureState());

            Assert.AreEqual(quest, restored.GetQuest());
            Assert.IsTrue(restored.IsComplete());
        }
    }
}
