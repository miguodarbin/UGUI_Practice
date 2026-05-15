using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 主要处理GamePanel的逻辑，并且这个类在Script Execution Order里已经把顺序调前了，确保Awake能初始化完实例
/// </summary>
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
    public Toggle musicToggle;


    public UnityAction onFireButtonClicked;
    public UnityAction<bool> onMusicToggleChanged;

    private void OnEnable()
    {
        fireButton.onClick.AddListener(() => { onFireButtonClicked?.Invoke(); });
        musicToggle.onValueChanged.AddListener(state => { onMusicToggleChanged?.Invoke(state); });
    }

    private void OnDisable()
    {
        if (this != Instance)
        {
            return;
        }

        fireButton.onClick.RemoveAllListeners();
        Instance = null;
    }
}