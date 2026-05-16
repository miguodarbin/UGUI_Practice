using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class GameData
{
    private static string playerName = "Player";

    public static string PlayerName
    {
        get => playerName;
        set
        {
            if (playerName != value && !string.IsNullOrEmpty(value))
            {
                playerName = value;
                OnPlayerNameChanged?.Invoke(value);
            }
        }
    }

    public static Action<string> OnPlayerNameChanged;


    private static float musicVolume = 1.0f;

    public static float MusicVolume
    {
        get => musicVolume;
        set
        {
            musicVolume = value;
            OnMusicVolumeChanged?.Invoke(value);
        }
    }

    public static Action<float> OnMusicVolumeChanged;
}