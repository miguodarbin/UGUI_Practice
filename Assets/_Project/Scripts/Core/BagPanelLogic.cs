using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BagPanelLogic : MonoBehaviour
{
    public static BagPanelLogic Instance { get; private set; }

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

    public Button addItem;
    public Button overlayBtn;

    private void OnEnable()
    {
        addItem.onClick.AddListener(AddItem);
        overlayBtn.onClick.AddListener(HideThis);
    }

    private void OnDisable()
    {
        addItem.onClick.RemoveListener(AddItem);
        overlayBtn.onClick.RemoveListener(HideThis);
    }
    
    private void Start()
    {
        GenerateItems(preItemCount);
        RefeshItemPos();
    }

    private void HideThis()
    {
        gameObject.SetActive(false);
    }

    public int column = 6;
    public int preItemCount = 2;

    public ScrollRect scrollRect;
    public GameObject item;
    private Rect itemRect;

    private Vector3 itemBornPos;
    private float cGap;
    private float rGap;

    private float gapX;
    private float gapY;

    private float offsetX;
    private float offsetY;

    private float contentHeight;

    private List<GameObject> itemList = new List<GameObject>();

    private void GenerateItems(int count)
    {
        for (int i = 0; i < count; i++)
        {
            itemList.Add(Instantiate(item, scrollRect.content.transform));
        }
    }

    private void AddItem()
    {
        itemList.Add(Instantiate(item, scrollRect.content.transform));
        RefeshItemPos();
        if (itemList.Count % column == 1)
        {
            StartCoroutine(MoveContentBottom());
        }
    }

    IEnumerator MoveContentBottom()
    {
        yield return null;
        while (scrollRect.verticalNormalizedPosition > 0.01)
        {
            scrollRect.verticalNormalizedPosition -= 0.01f;
            yield return null;
        }
    }

    [ContextMenu("refresh")]
    public void RefeshItemPos()
    {
        itemRect = (item.transform as RectTransform).rect;
        cGap = (scrollRect.content.rect.width - (column * itemRect.width)) / (column + 1);
        rGap = cGap;

        if ((itemList.Count % column) == 0)
        {
            contentHeight = (itemList.Count / column) * (itemRect.height + rGap) + rGap;
        }
        else
        {
            contentHeight = ((itemList.Count / column) + 1) * (itemRect.height + rGap) + rGap;
        }

        scrollRect.content.sizeDelta = new Vector2(scrollRect.content.sizeDelta.x, contentHeight);

        for (int i = 0; i < itemList.Count; i++)
        {
            offsetX = (i % column) * itemRect.width;
            gapX = (i % column) * cGap;
            itemBornPos.x = cGap + offsetX + gapX;

            offsetY = (i / column) * itemRect.height;
            gapY = (i / column) * rGap;
            itemBornPos.y = -rGap - offsetY - gapY;
            itemList[i].transform.localPosition = itemBornPos;
        }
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