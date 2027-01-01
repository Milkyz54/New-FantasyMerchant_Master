using FantasyMerchant.Map;
using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private static readonly string[] MirrorQuestions = {
            "Who are you?", "What do you want?", "Did you know Grandfather?",
            "Whose debt is it?", "Can it be paid?", "Why me?",
            "What did he leave?", "Are you lying?", "Do you enjoy this?",
            "Who signed first?", "What is the book?", "What was your name?" };
        private static readonly string[] MirrorAnswers = {
            "At present? The person keeping the figures straight.", "To see whether the lamps are still burning.",
            "He held the pen so tightly it split.", "The signature is his. The space beneath it is yours.",
            "Yes. I am obliged to tell you that much.", "He wrote a relationship where a name should go.",
            "A letter. Ask when it was written.", "I cannot. I can leave a great deal out.",
            "I used to like the sound of a page turning.", "A clerk. He thought he was signing for the paper.",
            "A book that gives you exactly what you write.", "I would rather not say. I would rather know." };

        private static readonly string[] MirrorPlaces = { "Lake Mirror", "Shop Mirror", "Tea Mirror", "House Mirror" };

        private bool LakeMirror => SceneManager.GetActiveScene().name == LakeNavContext.LakeSceneName;
        private bool AtMirror(int scene) => !world.Danger && (scene == 1 && LakeMirror ||
            scene == 2 && world.InTown && world.Hour >= 18 ||
            LakeMirror && book.ExtraQuestion && book.VisitedMirror(scene));

        private void MirrorLinks()
        {
            for (int n = 1; n <= 4; n++)
            {
                int scene = n;
                if (!book.HasPage(scene) || !(AtMirror(scene) || book.VisitedMirror(scene))) continue;
                ActionAt("Reflection"+scene, GameLanguage.Say(MirrorPlaces[scene-1])+(AtMirror(scene) && !book.Final.Closed?"   ?":""),
                    scene <= 2 ? 8 : 925, (scene - 1)%2 * 100 + 10, 350, () => LookAgain(scene), Skin.Blue);
            }
        }

        private void LookAgain(int scene, int answer = -1)
        {
            var image = Theatre(scene == 4 ? "sealMirror" : "mirror"+scene+"_0", answer >= 0);
            StartCoroutine(MirrorPlates.Move(image, scene, answer));
            if (answer < 0) SoundHost.Noise(scene == 1 ? "debt_water" : scene == 3 ? "debt_spoon" : "step_wood", .55f);
            int offset = (scene - 1) * 3;
            bool later = scene == 3 && (book.HasReply(3,0) ? book.TeaTruth : book.Solved(4));
            if (answer >= 0)
            {
                string reply = later && answer == 0 ? "No." : MirrorAnswers[offset+answer];
                Speech(book.Fourth.Called ? "Corin" : "???",reply);
                SealBack(()=>LookAgain(scene));
                return;
            }
            for (int n=0; n<3; n++)
            {
                int i=n;
                bool heard=book.HasReply(scene,i);
                string prompt=later && i==0 ? "Is he dead?" : MirrorQuestions[offset+i];
                ActionAt("Reflect"+i,prompt,565,35+i*110,718,()=>
                {
                    if (!book.HasReply(scene,i) && (!AtMirror(scene) ||
                        !new ThirdTrade().Commit(world,book,()=>book.AskMirror(scene,i)))) return;
                    LookAgain(scene,i);
                },heard?Skin.Blue:Skin.Plum).interactable=heard || AtMirror(scene) && book.MayAsk(scene,i);
            }
            ActionAt("Back","Back",-252,598,364,()=>ShowTab(1),Skin.Blue);
        }

        private void IsoldeAfter(int line)
        {
            string[] lines = {"I tried it on my hand first. See that little line?", "The ink?",
                "No. The crease. I didn’t have it yesterday."};
            SceneArt("lastInk", line == 1 ? "..." : "Isolde",lines[line]);
            SealBack(()=>ShowTab(0));
            ActionAt("Continue","...",610,405,650,()=>
            {
                if (line < 2) IsoldeAfter(line+1);
                else Guest(false,true);
            });
        }
    }
}
