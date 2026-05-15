using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public AudioSource audioSource;
    private GamePanelLogic gamePanelLogic;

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
        gamePanelLogic = GamePanelLogic.Instance;

        if (gamePanelLogic != null)
        {
            gamePanelLogic.onMusicToggleChanged += OnMusicToggleChanged;
            GameData.OnMusicVolumeChanged += ChangeMusicVolume;
        }
        else
        {
            Debug.LogError("GamePanelLogic.Instance == null");
        }
    }

    private void OnDisable()
    {
        if (gamePanelLogic != null)
        {
            gamePanelLogic.onMusicToggleChanged -= OnMusicToggleChanged;
        }

        gamePanelLogic = null;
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