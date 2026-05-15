using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    public AudioSource audioSource;
    public float volume = 1.0f;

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
        GamePanelLogic.Instance.onMusicToggleChanged += OnMusicToggleChanged;
    }

    public void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
        // audioSource.clip = clip;
        // audioSource.Play();
    }

    private void OnDisable()
    {
        if (GamePanelLogic.Instance == null)
        {
            return;
        }

        GamePanelLogic.Instance.onMusicToggleChanged -= OnMusicToggleChanged;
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