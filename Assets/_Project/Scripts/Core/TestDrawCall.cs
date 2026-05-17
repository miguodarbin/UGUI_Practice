using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class TestDrawCall : MonoBehaviour
{
    public  SpriteAtlas atlas;
    public 
    void Start()
    {
        GameObject go = new GameObject();
        go.AddComponent<SpriteRenderer>();
        go.GetComponent<SpriteRenderer>().sprite = atlas.GetSprite("100");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
