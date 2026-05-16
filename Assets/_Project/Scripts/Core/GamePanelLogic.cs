using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// 主要处理GamePanel的逻辑，并且这个类在Script Execution Order里已经把顺序调前了，确保Awake能初始化完实例
/// </summary>
public class GamePanelLogic : MonoBehaviour
{
    public static GamePanelLogic Instance { get; private set; }

    public Button fireButton;
    public Toggle musicToggle;
    public Button changeNameButton;
    public TextMeshProUGUI playerName;
    public Slider musicSlider;
    public Button openBag;
    public TMP_Dropdown dropdown;

    public Light mainLight;

    public UnityAction onFireButtonClicked;
    public UnityAction<bool> onMusicToggleChanged;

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
        playerName.SetText(GameData.PlayerName);
        musicSlider.value = GameData.MusicVolume;
    }

    private void OnEnable()
    {
        fireButton.onClick.AddListener(OnFireButtonClicked);
        musicToggle.onValueChanged.AddListener(OnMusicToggleValueChanged);
        changeNameButton.onClick.AddListener(OnChangeNameButtonClicked);
        GameData.OnPlayerNameChanged += OnNameDateChanged;
        musicSlider.onValueChanged.AddListener(OnMusicSliderValueChanged);
        openBag.onClick.AddListener(OnOpenBagClicked);
        dropdown.onValueChanged.AddListener(OnDropDownValueChanged);
    }

    private void OnDisable()
    {
        fireButton.onClick.RemoveListener(OnFireButtonClicked);
        musicToggle.onValueChanged.RemoveListener(OnMusicToggleValueChanged);
        changeNameButton.onClick.RemoveListener(OnChangeNameButtonClicked);
        GameData.OnPlayerNameChanged -= OnNameDateChanged;
        musicSlider.onValueChanged.RemoveListener(OnMusicSliderValueChanged);
        openBag.onClick.RemoveListener(OnOpenBagClicked);
        dropdown.onValueChanged.RemoveListener(OnDropDownValueChanged);
    }

    private void OnDropDownValueChanged(int value)
    {
        if (value == 1)
        {
            mainLight.transform.eulerAngles = new Vector3(-20, 0, 0);
        }

        else if (value == 0)
        {
            mainLight.transform.eulerAngles = new Vector3(90, 0, 0);
        }
        else
        {
            Debug.Log("?");
        }
    }

    private void OnOpenBagClicked()
    {
        UIManager.Instance.allPanel["BagPanel"].SetActive(true);
    }

    private void OnMusicSliderValueChanged(float value)
    {
        GameData.MusicVolume = value;
    }

    private void OnChangeNameButtonClicked()
    {
        UIManager.Instance.allPanel["ChangeNamePanel"].SetActive(true);
    }

    private void OnFireButtonClicked()
    {
        onFireButtonClicked?.Invoke();
    }

    private void OnMusicToggleValueChanged(bool state)
    {
        onMusicToggleChanged?.Invoke(state);
    }

    private void OnNameDateChanged(string date)
    {
        playerName.SetText(GameData.PlayerName);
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