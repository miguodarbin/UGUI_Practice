using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public AudioSource audioSource;
    public float volume = 1.0f;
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
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        gamePanelLogic = GamePanelLogic.Instance;

        if (gamePanelLogic != null)
        {
            gamePanelLogic.onMusicToggleChanged += OnMusicToggleChanged;
        }
        else
        {
            Debug.LogError("GamePanelLogic.Instance == null");
        }
    }

    public void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    private void OnDisable()
    {
        if (gamePanelLogic != null)
        {
            gamePanelLogic.onMusicToggleChanged -= OnMusicToggleChanged;
        }

        gamePanelLogic = null;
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
