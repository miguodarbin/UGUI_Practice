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

    public ScrollRect scrollRect;
    public Image item;
    public Camera uiCamera;
    private Vector3[] contentCorners = new Vector3[4];
    private Vector2 contentleftBottomPoint;
    private Vector2 contentRightBottomPoint;
    private float contentWidth;

    private void Update()
    {
        scrollRect.content.GetWorldCorners(contentCorners);
        contentleftBottomPoint = RectTransformUtility.WorldToScreenPoint(uiCamera, contentCorners[0]);
        contentRightBottomPoint = RectTransformUtility.WorldToScreenPoint(uiCamera, contentCorners[3]);
        contentWidth = Vector2.Distance(contentleftBottomPoint, contentRightBottomPoint);
    }


    private void OnDestroy()
    {
        if (this != Instance)
        {
            return;
        }

        Instance = null;
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 40;
        GUI.Label(new Rect(10, 10, 100, 100), "" + contentWidth, style);
        GUI.Label(new Rect(10, 210, 100, 100), "" + item.rectTransform.rect.size, style);
    }
}