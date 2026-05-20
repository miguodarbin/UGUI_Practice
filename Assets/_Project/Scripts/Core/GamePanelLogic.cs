using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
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
    public TextMeshProUGUI hpLabel;
    public HoldPressLogic holdPressLogic;

    public Image image;
    private bool isHold = false;
    private float allTimer = 0;
    private float holdTime = 0;
    private float holdTimeMax = 4;


    public Light mainLight;
    public Camera UICamera;

    public UnityAction onFireButtonClicked;
    public UnityAction<bool> onMusicToggleChanged;

    public Tank tank;

    public RectTransform controllerArea;
    public RectTransform controllerCore;
    public EventTrigger controllerTrigger;
    private EventTrigger.Entry controllerDragEntry = new EventTrigger.Entry();
    private EventTrigger.Entry controllerEndDragEntry = new EventTrigger.Entry();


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

        controllerDragEntry.eventID = EventTriggerType.Drag;
        controllerDragEntry.callback.AddListener(OnDragControllerCore);

        controllerEndDragEntry.eventID = EventTriggerType.EndDrag;
        controllerEndDragEntry.callback.AddListener(OnEndDragControllerCore);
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
        tank.onHpChange += OnHpChange;
        holdPressLogic.onPointerUp += OnPointerUp;
        holdPressLogic.onPointerDown += OnPointerDown;
        controllerTrigger.triggers.Add(controllerDragEntry);
        controllerTrigger.triggers.Add(controllerEndDragEntry);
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
        tank.onHpChange -= OnHpChange;
        holdPressLogic.onPointerUp -= OnPointerUp;
        holdPressLogic.onPointerDown -= OnPointerDown;
        controllerTrigger.triggers.Remove(controllerDragEntry);
        controllerTrigger.triggers.Remove(controllerEndDragEntry);
    }

    private Vector2 offsetValue;

    private float areaR;
    Vector2 mousePosition = Vector2.zero;
    Vector2 mouseDirection = Vector2.zero;

    public event UnityAction<Vector2> onDragControllerCore;
    public event UnityAction onEndDragControllerCore;

    public void OnDragControllerCore(BaseEventData inEventData)
    {
        var eventData = inEventData as PointerEventData;
        areaR = controllerArea.rect.width / 2;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(controllerArea, Input.mousePosition, eventData.pressEventCamera, out mousePosition);

        if (mousePosition.magnitude < areaR)
        {
            controllerCore.anchoredPosition = mousePosition;
        }
        else
        {
            controllerCore.anchoredPosition = mousePosition.normalized * areaR;
        }

        mouseDirection = mousePosition.normalized;
        onDragControllerCore?.Invoke(mouseDirection);
    }

    public void OnEndDragControllerCore(BaseEventData inEventData)
    {
        controllerCore.DOAnchorPos(Vector2.zero, 0.15f).SetEase(Ease.OutQuad);
        onEndDragControllerCore?.Invoke();
    }


    private void Update()
    {
        if (isHold)
        {
            allTimer += Time.deltaTime;
            JudgeHoldTime();
        }
    }


    //用EventTrigger去管理UI对象的交互事件给到外部监听这个交互事件的函数参数是 基类BaseEventData
    //因为StandaloneInputModule给到的数据确实是子类的EventData比如PointerEventData，但包装这个EventData不能直接用PointerEventData
    //不然的话，这个包装就不能装别的了，比如要还装Axis的EventData等等，所以弄个基类作为包装，让调用者自己去转换成需要用的子类型
    public void OnTestTriggerUp(BaseEventData eventData)
    {
        var eventdata = eventData as PointerEventData;
        Debug.Log($"代码添加{eventdata.position}");
    }


    // public void OnTestTriggerEnter(BaseEventData eventData)
    // {
    //     var eventdata = eventData as PointerEventData;
    //     Debug.Log($"面板拖拽{eventdata.position}");
    // }

    public void OnPointerDown()
    {
        isHold = true;
    }

    public void OnPointerUp()
    {
        isHold = false;
        allTimer = 0;
        holdTime = 0;
        image.fillAmount = 0;
    }


    private void JudgeHoldTime()
    {
        if (allTimer > 0.2f)
        {
            image.fillAmount = holdTime / holdTimeMax;
            holdTime += Time.deltaTime;
            if (holdTime >= holdTimeMax)
            {
                tank.addHp(10);
                holdTime = 0;
            }
        }
    }

    private void OnHpChange(int value)
    {
        hpLabel.SetText($"HP:{value}");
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