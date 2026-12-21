using System.Reflection;
using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.PlayMode
{
    public sealed class LiveDialoguePlayModeTests
    {
        [Test]
        public void LiveDialogue_AllTenActorsRenderMatchingLinesAndRepeatTalkOnlyScoresOnce()
        {
            var go = new GameObject("DialogueVerification");
            const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
            var talk = go.AddComponent<TalkInteraction>();
            var panel = DialoguePanel.Instance ?? go.AddComponent<DialoguePanel>();
            var rel = NPCRelationshipSystem.Instance ?? go.AddComponent<NPCRelationshipSystem>();
            var body = typeof(DialoguePanel).GetField("bodyText", hidden).GetValue(panel);
            string Body() => (string)body.GetType().GetProperty("text").GetValue(body);
            var show = typeof(TalkInteraction).GetMethod("ShowRegularDialogueFor", hidden);
            var interact = typeof(TalkInteraction).GetMethod("TryTalkTo", hidden);
            int checks = 0;
            try
            {
                foreach (string id in new[] { "niko","puri","marisa","marin","namisa","ayumi","astra","rawin","set","mawinie" })
                {
                    Assert.IsTrue(rel.TryGetRelationshipState(id, out var state));
                    var saved = JsonUtility.ToJson(state);
                    try
                    {
                        state.married = state.talkedToday = false;
                        state.redHearts = state.pinkHearts = state.giftsTowardNextHeart = 0;
                        interact.Invoke(talk, new object[] { id });
                        Assert.IsTrue(panel.IsOpen);
                        panel.Close();
                        interact.Invoke(talk, new object[] { id });
                        Assert.AreEqual(1, state.giftsTowardNextHeart);
                        panel.Close();
                        foreach (var step in new[] { 0, 3, 6, 9, 10, 11 })
                        {
                            state.redHearts = Mathf.Min(step, 10);
                            state.pinkHearts = step >= 10 && id != "niko" ? 10 : 0;
                            state.married = step == 11 && id != "niko";
                            var expected = step < 3 ? DialogueCatalog.Stage.Stranger :
                                step < 6 ? DialogueCatalog.Stage.Friend :
                                step < 9 || id == "niko" ? DialogueCatalog.Stage.CloseFriend :
                                state.married ? DialogueCatalog.Stage.Married : DialogueCatalog.Stage.Romantic;
                            show.Invoke(talk, new object[] { id, id });
                            Assert.IsTrue(panel.IsOpen);
                            CollectionAssert.Contains(DialogueCatalog.Instance.GetLinesForStage(id, expected), Body(), id);
                            Assert.AreNotEqual("...", Body());
                            panel.Close();
                            checks++;
                        }
                    }
                    finally { JsonUtility.FromJsonOverwrite(saved, state); }
                }
                Assert.AreEqual(60, checks);
            }
            finally { panel.Close(); Object.Destroy(go); }
        }
    }
}
