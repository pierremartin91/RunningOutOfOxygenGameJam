using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource PlayerSource;
    public AudioSource MusicSource;

    public AudioClip MainMenuMusic;
    public AudioClip GameMusic;
    public AudioClip SiphonOxygenSFX;
    public AudioClip ButtonPressSFX;



    public static AudioManager Instance;

    public void Awake()
    {
        Instance = this;
    }

    public void PlayerOneShot(AudioClip audio)
    {
        PlayerSource.PlayOneShot(audio);
    }

    public void PlayerLoopStart(AudioClip audio)
    {
        PlayerSource.loop = true;
        PlayerSource.clip = audio;
        PlayerSource.Play();
    }

    public void PlayMusic(AudioClip audio)
    {
        MusicSource.loop = true;
        MusicSource.clip = audio;
        MusicSource.Play();
    }

    public void PlayerLoopStop()
    {
        PlayerSource.loop = false;
        PlayerSource.Stop();
    }
}
