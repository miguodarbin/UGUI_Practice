using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestAdd : MonoBehaviour
{
    public UIButton button;
    void Start()
    {
        button = this.GetComponent<UIButton>();
        button.onClick.Add(new EventDelegate(() => { Debug.Log("??"); }));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
