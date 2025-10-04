using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public sound[] musicSound, sfxSounds;
    public AudioSource musicSoure, sfxSoure;
    public void Awake()
    {
        if(Instance==null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

        }
        else
        {
            Destroy(gameObject);

        }
    }
    private void Start()
    {
        PlayMusic("Theme");
    }
    public void PlayMusic(String name)
    {
        
        sound s = Array.Find(musicSound, x => x.name == name);

        if (s ==null)
        {
            Debug.Log("Sound not found");
        }
        else
        {
            musicSoure.clip = s.clip;
            musicSoure.Play();

        }
    }
    public void PlaySFX(String name)
    {

        sound s = Array.Find(sfxSounds, x => x.name == name);

        if (s == null)
        {
            Debug.Log("Sound not found");
        }
        else
        {
            sfxSoure.PlayOneShot(s.clip);
        }
       
    }
    public void ToggleMusic()
    {
        
        musicSoure.mute = !musicSoure.mute;

    }
    public void ToggleSFX()
    {
        sfxSoure.mute = !musicSoure.mute;
       
    }
    public void MusiVolume(float volume)
    {
        musicSoure.volume = volume;
    }    
    public void SFXvolume(float Volume)
    {
        sfxSoure.volume = Volume;
    }
}
