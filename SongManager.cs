
using UnityEngine;

public class SongManager : MonoBehaviour
{
    public MarimbaKey[] keys;

    private SongData currentSong;
    private int currentNoteIndex = 0;

    public void StartSong(SongData song)
    {
        if (song == null || song.notes == null || song.notes.Length == 0)
        {
            Debug.LogWarning("Cannot start an empty or missing song.");
            return;
        }

        currentSong = song;
        currentNoteIndex = 0;

        Debug.Log("Now playing: " + song.songName);

        UpdateHighlight();
    }

    public void OnKeyHit(Note playedNote)
    {
        if (currentSong == null)
            return;

        if (currentNoteIndex >= currentSong.notes.Length)
            return;

        // Check whether the correct note was played
        if (playedNote != currentSong.notes[currentNoteIndex])
            return;

        // Advance to the next note
        currentNoteIndex++;

        // Check whether the song is finished
        if (currentNoteIndex >= currentSong.notes.Length)
        {
            FinishSong();
            return;
        }

        UpdateHighlight();
    }

    private void UpdateHighlight()
    {
        Note expectedNote = currentSong.notes[currentNoteIndex];

        foreach (MarimbaKey key in keys)
        {
            if (key != null)
                key.SetHighlight(key.note == expectedNote);
        }
    }

    private void FinishSong()
    {
        foreach (MarimbaKey key in keys)
        {
            if (key != null)
                key.SetHighlight(false);
        }

        Debug.Log("Song completed!");

        currentSong = null;
    }
}
