using System;
using System.Collections;
using FantasyMerchant.Sounds;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private Coroutine nextSong;

        /// <summary>The music of a scene. It goes on while its pages are turned, and another one waits until the first has faded. Null ends it.</summary>
        private void Sing(string id)
        {
            if(nextSong!=null) StopCoroutine(nextSong);
            nextSong=null;
            string now=SoundHost.PieceNow;
            if(now==id) return;
            if(id==null) SoundHost.EndPiece(1.5f);
            else if(now==null) SoundHost.Piece(id);
            else nextSong=StartCoroutine(Follow(id));
        }

        private static IEnumerator Follow(string id)
        {
            SoundHost.EndPiece(.7f);
            yield return new WaitForSecondsRealtime(.8f);
            SoundHost.Piece(id);
        }

        /// <summary>The music goes with the last page.</summary>
        private void EndStorySong()
        {
            if(nextSong!=null) StopCoroutine(nextSong);
            nextSong=null;
            if(SoundHost.PieceNow is { } song && (song=="last_dawn" || song.StartsWith("last_song",StringComparison.Ordinal))) SoundHost.EndPiece();
        }
    }
}
