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
        fireButton.onClick.AddListener(OnFireButtonClicked);
        musicToggle.onValueChanged.AddListener(OnMusicToggleValueChanged);
    }

    private void OnDisable()
    {
        fireButton.onClick.RemoveListener(OnFireButtonClicked);
        musicToggle.onValueChanged.RemoveListener(OnMusicToggleValueChanged);
    }

    private void OnFireButtonClicked()
    {
        onFireButtonClicked?.Invoke();
    }

    private void OnMusicToggleValueChanged(bool state)
    {
        onMusicToggleChanged?.Invoke(state);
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
