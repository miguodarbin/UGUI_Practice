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
            if (playerName != value && value != "")
            {
                Debug.Log(value);
                playerName = value;
                OnPlayerNameChanged?.Invoke(value);
            }
        }
    }

    public static Action<string> OnPlayerNameChanged;
}