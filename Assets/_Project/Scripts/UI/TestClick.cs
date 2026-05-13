using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestClick : MonoBehaviour
{
    private void Start()
    {
        Image image = GetComponent<Image>();
        //image.sprite = Resources.Load<Sprite>("yellowBG");
        (this.transform as RectTransform).sizeDelta = new Vector2(200, 200);
    }
}
