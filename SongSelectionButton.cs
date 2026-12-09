using UnityEngine;

public class SongSelectionButton : MonoBehaviour
{
    public SongData song;
    public SongManager songManager;

    public void SelectSong()
    {
        if (song != null && songManager != null)
        {
            songManager.StartSong(song);
        }
    }
}