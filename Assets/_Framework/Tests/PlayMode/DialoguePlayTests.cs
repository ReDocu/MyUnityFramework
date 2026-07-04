using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Framework.Conditions;
using Framework.Dialogue;
using Framework.Persistence;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    // Flippable predicate evaluator used to drive condition-gated dialogue choices and quest objectives.
    public class FlagEvaluator : MonoBehaviour, IPredicateEvaluator
    {
        public string Predicate = "Gate";
        public bool? Answer = false;

        public bool? Evaluate(string predicate, string[] parameters) =>
            predicate == Predicate ? Answer : null;
    }

    public class DialoguePlayTests
    {
        private static void SetProp(object o, string prop, object val) =>
            o.GetType().GetProperty(prop).GetSetMethod(true).Invoke(o, new[] { val });

        private static void SetField(object o, string field, object val) =>
            o.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(o, val);

        private static DialogueNode Node(string name, bool player, Condition condition = null)
        {
            var n = ScriptableObject.CreateInstance<DialogueNode>();
            n.name = name;
            SetProp(n, "IsPlayerSpeaking", player);
            if (condition != null) SetField(n, "_condition", condition);
            return n;
        }

        private static Framework.Dialogue.Dialogue Graph(DialogueNode root, IEnumerable<string> childIds, params DialogueNode[] all)
        {
            SetField(root, "_children", new List<string>(childIds));
            var d = ScriptableObject.CreateInstance<Framework.Dialogue.Dialogue>();
            SetField(d, "_nodes", new List<DialogueNode>(all));
            d.OnAfterDeserialize();
            return d;
        }

        private static Condition Gate(string predicate)
        {
            var c = new Condition();
            JsonUtility.FromJsonOverwrite(
                "{\"_and\":[{\"_or\":[{\"_predicate\":\"" + predicate + "\",\"_parameters\":[],\"_negate\":false}]}]}",
                c);
            return c;
        }

        [UnityTest]
        public IEnumerator PlayerConversant_StartAndQuit_RaiseOnConversationUpdated_AndNoSubscriberNoThrow()
        {
            var root = Node("root", player: false);
            var dialogue = ScriptableObject.CreateInstance<Framework.Dialogue.Dialogue>();
            SetField(dialogue, "_nodes", new List<DialogueNode> { root });
            dialogue.OnAfterDeserialize();

            var aiGo = new GameObject("ai");
            var ai = aiGo.AddComponent<AIConversant>();
            SetProp(ai, "Dialogue", dialogue);

            var playerGo = new GameObject("player");
            var player = playerGo.AddComponent<PlayerConversant>();
            yield return null;

            int updates = 0;
            player.OnConversationUpdated += () => updates++;

            ai.StartDialogue(player); // interaction seam: AIConversant drives PlayerConversant
            Assert.AreEqual(1, updates);
            Assert.IsTrue(player.IsActive());

            player.Quit();
            Assert.AreEqual(2, updates);
            Assert.IsFalse(player.IsActive());

            // Regression: the original raised the event unguarded and threw with no UI subscribed.
            var soloGo = new GameObject("solo");
            var solo = soloGo.AddComponent<PlayerConversant>();
            Assert.DoesNotThrow(() =>
            {
                solo.StartDialogue(ai, dialogue);
                solo.Quit();
            });

            UnityEngine.Object.DestroyImmediate(aiGo);
            UnityEngine.Object.DestroyImmediate(playerGo);
            UnityEngine.Object.DestroyImmediate(soloGo);
            UnityEngine.Object.DestroyImmediate(dialogue);
            UnityEngine.Object.DestroyImmediate(root);
        }

        [UnityTest]
        public IEnumerator PlayerConversant_GetChoices_FiltersByCondition_AsPredicateChanges()
        {
            var root = Node("root", player: false);
            var openChoice = Node("open", player: true);
            var gatedChoice = Node("gated", player: true, condition: Gate("Gate"));
            var dialogue = Graph(root, new[] { "open", "gated" }, root, openChoice, gatedChoice);

            var aiGo = new GameObject("ai");
            var ai = aiGo.AddComponent<AIConversant>();

            var playerGo = new GameObject("player");
            var flag = playerGo.AddComponent<FlagEvaluator>();
            flag.Predicate = "Gate";
            flag.Answer = false;
            var player = playerGo.AddComponent<PlayerConversant>();
            yield return null;

            player.StartDialogue(ai, dialogue);

            Assert.AreEqual(1, player.GetChoices().Count(), "Gate closed: only the ungated choice is offered.");

            flag.Answer = true;
            Assert.AreEqual(2, player.GetChoices().Count(), "Gate open: both choices are offered.");

            player.Next();
            Assert.IsTrue(player.IsChoosing(), "Next enters the choosing state when player responses exist.");

            UnityEngine.Object.DestroyImmediate(aiGo);
            UnityEngine.Object.DestroyImmediate(playerGo);
            UnityEngine.Object.DestroyImmediate(dialogue);
            UnityEngine.Object.DestroyImmediate(root);
            UnityEngine.Object.DestroyImmediate(openChoice);
            UnityEngine.Object.DestroyImmediate(gatedChoice);
        }

        [UnityTest]
        public IEnumerator QuestList_OnUpdated_FiresOnAdd_AndOnCompleteObjective()
        {
            var quest = ScriptableObject.CreateInstance<Quest>();
            quest.name = "Q";
            JsonUtility.FromJsonOverwrite("{\"_objectives\":[{\"reference\":\"o1\"}]}", quest);

            var go = new GameObject("questlog");
            var list = go.AddComponent<QuestList>();
            yield return null;

            int updates = 0;
            list.OnUpdated += () => updates++;

            list.AddQuest(quest);
            Assert.AreEqual(1, updates);

            list.CompleteObjective(quest, "o1");
            Assert.AreEqual(2, updates);

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(quest);
        }

        [UnityTest]
        public IEnumerator QuestList_Update_AutoCompletesConditionObjective_AndRaisesOnQuestCompleted()
        {
            var quest = ScriptableObject.CreateInstance<Quest>();
            quest.name = "AutoQ";
            JsonUtility.FromJsonOverwrite(
                "{\"_objectives\":[{\"reference\":\"o1\",\"usesCondition\":true,\"completionCondition\":" +
                "{\"_and\":[{\"_or\":[{\"_predicate\":\"Done\",\"_parameters\":[],\"_negate\":false}]}]}}]}", quest);

            var go = new GameObject("questlog");
            var flag = go.AddComponent<FlagEvaluator>();
            flag.Predicate = "Done";
            flag.Answer = false;
            var list = go.AddComponent<QuestList>();
            yield return null;

            Quest completed = null;
            list.OnQuestCompleted += q => completed = q;
            list.AddQuest(quest);

            // Predicate false: the objective stays incomplete across frames.
            yield return null;
            yield return null;
            Assert.IsNull(completed);

            // Predicate becomes true: Update() auto-completes and raises the reward seam.
            flag.Answer = true;
            yield return null;
            Assert.AreEqual(quest, completed);

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(quest);
        }

        [UnityTest]
        public IEnumerator QuestList_ISaveable_RoundTripsThroughSaveableEntity()
        {
            var quest = ScriptableObject.CreateInstance<Quest>();
            quest.name = "SaveQ";
            JsonUtility.FromJsonOverwrite("{\"_objectives\":[{\"reference\":\"o1\"},{\"reference\":\"o2\"}]}", quest);

            var go = new GameObject("player");
            var entity = go.AddComponent<SaveableEntity>();
            var list = go.AddComponent<QuestList>();
            yield return null;

            list.AddQuest(quest);
            list.CompleteObjective(quest, "o1");
            JObject state = entity.CaptureState();

            var go2 = new GameObject("player2");
            var entity2 = go2.AddComponent<SaveableEntity>();
            var list2 = go2.AddComponent<QuestList>();
            yield return null;

            entity2.RestoreState(state);

            // The in-memory quest is not under Resources, so GetByName leaves the restored quest null;
            // the completed-objective data still round-trips through the JToken (see risks note).
            Assert.AreEqual(1, list2.GetStatuses().Count());
            var restored = list2.GetStatuses().First();
            Assert.AreEqual(1, restored.GetCompletedCount());
            Assert.IsTrue(restored.IsObjectiveComplete("o1"));
            Assert.IsFalse(restored.IsObjectiveComplete("o2"));

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(go2);
            UnityEngine.Object.DestroyImmediate(quest);
        }

        [UnityTest]
        public IEnumerator DialogueTrigger_Invokes_OnlyForMatchingActionToken()
        {
            var go = new GameObject("trigger");
            var trigger = go.AddComponent<DialogueTrigger>();

            int fired = 0;
            var evt = new UnityEvent();
            evt.AddListener(() => fired++);
            SetField(trigger, "_onTrigger", evt);
            SetField(trigger, "_action", "ring");
            yield return null;

            trigger.Trigger("nope");
            Assert.AreEqual(0, fired, "Non-matching token does not fire the event.");

            trigger.Trigger("ring");
            Assert.AreEqual(1, fired, "Matching token fires the event.");

            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
