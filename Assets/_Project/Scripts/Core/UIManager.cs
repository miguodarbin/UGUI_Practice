using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            FindChildWithTag(transform, "UIPanel");
            RegistUIPanel();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        cacheResolution = new Vector2(Screen.width, Screen.height);
        allPanel["GamePanel"]?.SetActive(true);
    }

    private List<Transform> result = new List<Transform>();
    public Dictionary<string, GameObject> allPanel = new Dictionary<string, GameObject>();

    public void RegistUIPanel()
    {
        foreach (Transform child in result)
        {
            allPanel.Add(child.name, child.gameObject);
            child.gameObject.SetActive(false);
        }
    }


    private Vector2 cacheResolution;

    private void Update()
    {
        if (BagPanelLogic.Instance != null)
        {
            if (cacheResolution.x != Screen.width || cacheResolution.y != Screen.height)
            {
                cacheResolution.x = Screen.width;
                cacheResolution.y = Screen.height;


                StartCoroutine(RefeshBagItems());
            }
        }
    }

    IEnumerator RefeshBagItems()
    {
        yield return null;
        BagPanelLogic.Instance.RefeshItemPos();
    }

    /// <summary>
    /// 无论失活与否，查找传入对象的所有字对象，看看是否和targetTag匹配
    /// </summary>
    public void FindChildWithTag(Transform father, string targetTag)
    {
        if (father.transform.CompareTag(targetTag))
        {
            result.Add(father.transform);
        }

        foreach (Transform child in father.transform)
        {
            FindChildWithTag(child, targetTag);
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