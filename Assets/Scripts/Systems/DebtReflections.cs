using UnityEngine;

namespace FantasyMerchant.Story
{
    public sealed partial class DebtJournal
    {
        // Three questions at each mirror. Pages three and four predate this mask.
        [SerializeField] private int reflectionReplies;
        [SerializeField] private bool teaTruth;
        public bool TeaTruth => Third.ReflectionChoice == 2 || teaTruth;

        private int Replies(int scene)
        {
            if (scene < 1 || scene > 4) return 0;
            int bits = (reflectionReplies >> ((scene - 1) * 3)) & 7;
            if (scene == 3 && Third.ReflectionChoice > 0)
                bits |= 1 << Mathf.Max(0, Third.ReflectionChoice - 2);
            if (scene == 4)
                for (int i = 0; i < 3; i++) if (Fourth.Asked(i)) bits |= 1 << i;
            return bits;
        }

        public bool HasReply(int scene, int i) => i >= 0 && i < 3 && (Replies(scene) & (1 << i)) != 0;
        public bool VisitedMirror(int scene) => Replies(scene) != 0;
        public bool ExtraQuestion
        {
            get
            {
                if (!Solved(2) || Final.Closed) return false;
                for (int scene = 1; scene <= 4; scene++)
                {
                    int bits = Replies(scene);
                    if ((bits & (bits - 1)) != 0) return false;
                }
                return true;
            }
        }

        public bool MayAsk(int scene, int i) => scene >= 1 && scene <= 4 && i >= 0 && i < 3 &&
            HasPage(scene) && !Final.Closed && !HasReply(scene, i) && (!VisitedMirror(scene) || ExtraQuestion);

        public bool AskMirror(int scene, int i)
        {
            if (!MayAsk(scene, i)) return false;
            if (scene == 4) return Fourth.Ask(this, i);
            if (scene == 3 && !VisitedMirror(3))
                return Third.Ask(i == 0 ? (Solved(4) ? 2 : 1) : i + 2);
            if (scene == 3 && i == 0) teaTruth = Solved(4);
            reflectionReplies |= 1 << ((scene - 1) * 3 + i);
            return true;
        }
    }
}
