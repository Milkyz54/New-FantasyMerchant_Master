#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The closed account is read again with the real buttons, and what is heard is written down.</summary>
    public sealed class ForgottenDebtMusicPlayModeTests
    {
        [UnityTearDown]
        public IEnumerator LeaveTestWorld()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.name != "Main") yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterMusic"));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator EachEndingHasItsMusic_AndTheMorningAfterSigningStaysSilent()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingTitleScreenModal.Hide();
            for (int i = 0; i < 20; i++) yield return null;
            const BindingFlags inside = BindingFlags.Instance | BindingFlags.NonPublic;
            var world = Object.FindFirstObjectByType<DebtOpening>();
            var book = world.Book;
            var result = typeof(FinalAccount).GetField("result", inside);
            var heard = new List<string>();
            SoundHost.Sounded += heard.Add;
            DebtJournalPanel panel = null;
            try
            {
                foreach (var way in new[] { Settlement.Pay, Settlement.Town, Settlement.Sign })
                {
                    string song = "last_song" + (int)way;
                    result.SetValue(book.Final, way);
                    panel = DebtJournalPanel.Open(book, null, world);
                    Assert.IsNotNull(panel);
                    void Click(string name) => panel.GetComponentsInChildren<Button>().First(b => b.name == name && b.isActiveAndEnabled).onClick.Invoke();
                    bool There(string name) => panel.GetComponentsInChildren<Button>().Any(b => b.name == name && b.isActiveAndEnabled);
                    typeof(DebtJournalPanel).GetMethod("Aftercare", inside).Invoke(panel, null);
                    yield return null;
                    heard.Clear();
                    Click("Replay");
                    Assert.AreEqual(1, heard.Count(h => h == song), $"{way}: its music begins with the first line");
                    yield return new WaitForSecondsRealtime(.6f);
                    Assert.AreEqual(song, SoundHost.PieceNow);
                    for (int line = 0; line < (way == Settlement.Town ? 2 : 3); line++) { Click("Next"); yield return null; }
                    Assert.AreEqual(1, heard.Count(h => h.StartsWith("last_song")), $"{way}: turning a page does not begin it anew");
                    Assert.IsFalse(heard.Contains("last_dawn"), $"{way}: the song fades before the morning begins");
                    yield return new WaitForSecondsRealtime(2.2f);
                    Assert.AreEqual(way != Settlement.Sign, heard.Contains("last_dawn"), $"{way}: the first morning");
                    Assert.AreEqual(way == Settlement.Sign ? null : "last_dawn", SoundHost.PieceNow, $"{way}: two seconds into the morning");
                    for (int i = 0; i < 4 && !There("Replay"); i++) { Click("Next"); yield return null; }
                    Assert.IsTrue(There("Replay"), $"{way} leads to the page of the closed account");
                    Click("Replay");
                    yield return new WaitForSecondsRealtime(1.2f);
                    Assert.AreEqual(song, SoundHost.PieceNow, $"{way}: read once more, it is sung once more");
                    Click("Close");
                    panel = null;
                    yield return new WaitForSecondsRealtime(.8f);
                    Assert.IsNull(SoundHost.PieceNow, $"{way}: the music goes with the book");
                }
            }
            finally
            {
                SoundHost.Sounded -= heard.Add;
                result.SetValue(book.Final, Settlement.None);
                if (panel) panel.Close();
            }
        }
    }
}
#endif
