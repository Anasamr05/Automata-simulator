using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;
    private AudioSource _audioSource;
    public  AudioSource _as;

    void Awake()
    {
     
        // If an instance already exists, destroy this one so we don't have overlapping music.
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _audioSource = GetComponent<AudioSource>();
    }

    public void ToggleMute()
    {
        _audioSource.mute = !_audioSource.mute;
    }


    public bool IsMuted() => _audioSource.mute;

    public void genbtn()
    {
        
        _as.Play();
    }
}