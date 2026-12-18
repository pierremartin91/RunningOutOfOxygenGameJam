using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource PlayerSource;
    public AudioSource MusicSource;

    public AudioClip MainMenuMusic;
    public AudioClip GameMusic;
    public AudioClip SiphonOxygenSFX;
    public AudioClip ButtonPressSFX;
    public List<AudioClip> DeathDialogues = new List<AudioClip>();



    public static AudioManager Instance;

    public void Awake()
    {
        Instance = this;
    }

    public void PlayerOneShot(AudioClip audio)
    {
        PlayerSource.PlayOneShot(audio);
    }

    public void PlayerRandomOneShot()
    {
        PlayerSource.PlayOneShot(DeathDialogues[Random.Range(0, DeathDialogues.Count)]);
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
