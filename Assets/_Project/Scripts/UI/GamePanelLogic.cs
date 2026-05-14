using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GamePanelLogic : MonoBehaviour
{
    public static GamePanelLogic Instance { get; private set; }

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

    public Button fireButton;
    
    public UnityAction onFireButtonClicked;

    private void OnEnable()
    {
        fireButton.onClick.AddListener(() => { onFireButtonClicked?.Invoke(); });
    }

    


    private void OnDisable()
    {
        fireButton.onClick.RemoveAllListeners();
    }
}