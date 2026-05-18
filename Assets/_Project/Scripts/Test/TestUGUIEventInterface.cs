using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TestUGUIEventInterface : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerDownHandler,IPointerUpHandler,IDragHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        //Debug.Log("鼠标进入");
       
    }

    public void OnPointerExit(PointerEventData eventData)
    {
       // Debug.Log("鼠标离开");
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Debug.Log("鼠标按下");
        // Debug.Log(eventData.position);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        //Debug.Log("鼠标抬起");
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log(eventData.delta);
    }
}
