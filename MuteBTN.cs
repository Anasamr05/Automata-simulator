using UnityEngine;
using UnityEngine.UI;

public class MuteButton : MonoBehaviour
{
    public void OnMuteClicked()
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.ToggleMute();
            
            // Optional: Update button text/icon here
            Debug.Log("Muted: " + MusicManager.Instance.IsMuted());
            GetComponent<AudioSource>().Play(); // Play click sound
        }
        
    }
}