using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public sound[] musicSounds, sfxSounds;
    public AudioSource musicSource, sfxSource;

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            //仅添加一次
            SceneManager.sceneLoaded += killSequence;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void killSequence(Scene scene, LoadSceneMode mode)
    {
        //暂停所有正在播放的动画
        var list = DOTween.PlayingTweens();
        if (list != null)
            foreach (var tween in list)
            {
                tween.Kill();
            }
    }
    public void PlayMusic(string name)
    {
        sound s = Array.Find(musicSounds, x => x.name == name);
        if (s != null)
        {
            musicSource.clip = s.clip;
            musicSource.Play();
        }
    }
    public void PlaySfx(string name)
    {
        sound s = Array.Find(sfxSounds, x => x.name == name);
        if (s != null)
        {
            sfxSource.PlayOneShot(s.clip);
        }

    }
    public void ToggleMusic()
    {
        musicSource.mute = !musicSource.mute;

    }
    public void ToggleSFX()
    {
        sfxSource.mute = !sfxSource.mute;
    }
    public void MusicVolume(float volume)
    {
        musicSource.volume = volume;
    }
    public void SFXVolume(float volume)
    {
        sfxSource.volume = volume;
    }
}

