using UnityEngine;

public enum Note
{
    C4, CS4, D4, DS4, E4, F4, FS4, G4, GS4, A4, AS4, B4,
    C5, CS5, D5, DS5, E5, F5, FS5, G5, GS5, A5, AS5, B5, C6
}

[CreateAssetMenu(fileName = "NewSong", menuName = "Marimba/Song")]
public class SongData : ScriptableObject
{
    public string songName;
    public Note[] notes;
}
