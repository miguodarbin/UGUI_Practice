using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public AudioSource audioSource;

    private void OnMusicToggleChanged(bool state)
    {
        if (state)
        {
            audioSource.mute = false;
        }
        else
        {
            audioSource.mute = true;
        }
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            FirstInit();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void FirstInit()
    {
        ChangeMusicVolume(GameData.MusicVolume);
    }

    private void OnEnable()
    {
        if (GamePanelLogic.Instance != null)
        {
            GamePanelLogic.Instance.onMusicToggleChanged += OnMusicToggleChanged;
            GameData.OnMusicVolumeChanged += ChangeMusicVolume;
        }
        else
        {
            StartCoroutine(SubscribeDelay());
        }
    }

    private int timer = 0;

    IEnumerator SubscribeDelay()
    {
        while (GamePanelLogic.Instance == null)
        {
            timer++;
            if (timer >= 1000)
            {
                Debug.LogError("超时");
                break;
            }

            yield return null;
        }


        GamePanelLogic.Instance.onMusicToggleChanged += OnMusicToggleChanged;
        GameData.OnMusicVolumeChanged += ChangeMusicVolume;
    }

    private void OnDisable()
    {
        if (GamePanelLogic.Instance != null)
        {
            GamePanelLogic.Instance.onMusicToggleChanged -= OnMusicToggleChanged;
        }
    }


    public void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }


    private void ChangeMusicVolume(float volume)
    {
        audioSource.volume = volume;
    }

    private void OnDestroy()
    {
        if (this != Instance)
        {
            return;
        }

        Instance = null;
    }
}