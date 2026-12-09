using UnityEngine;

public class MarimbaKey : MonoBehaviour
{
    [Header("Key Settings")]
    public Note note;
    public AudioSource audioSource;
    public AudioClip noteSound;

    [Header("Highlight")]
    public GameObject glowObject;

    [Header("Song Manager")]
    public SongManager songManager;

    private void Start()
    {
        SetHighlight(false);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Mallet"))
            return;

        // Always play the note when struck
        audioSource.PlayOneShot(noteSound);

        // Notify the song manager
        songManager.OnKeyHit(note);
    }

    public void SetHighlight(bool enabled)
    {
        if (glowObject != null)
            glowObject.SetActive(enabled);
    }
}
