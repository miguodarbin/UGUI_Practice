using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankPro : MonoBehaviour
{
    public Camera mainCamera;
    public GameObject target;
    
    public BulletPool bulletPool;
    private Vector3 myMouseScreenPosition;
    private Vector3 myMouseWorldPosition;
    private Vector2 screenCenterPoint;

    private Vector3 mouseWorldDirection;

    Quaternion bulletRotation;

    public float z = 10;


    void Start()
    {
        mainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        myMouseScreenPosition = Input.mousePosition;
        myMouseScreenPosition.z = z;
        myMouseWorldPosition = mainCamera.ScreenToWorldPoint(myMouseScreenPosition);
        //target.transform.position = myMouseWorldPosition;
        mouseWorldDirection = (myMouseWorldPosition - Vector3.zero).normalized;

        bulletRotation = Quaternion.LookRotation(mouseWorldDirection);

        if (Input.GetMouseButtonDown(0))
        {
            
            bulletPool.GetBullet(myMouseWorldPosition, bulletRotation);
        }
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 40;
        GUI.Label(new Rect(10, 10, 100, 100), "myMouseScreenPosition" + myMouseScreenPosition, style);
        //GUI.Label(new Rect(10, 210, 100, 100), "playerToTargetWorldDirection " + playerToTargetWorldDirection, style);
    }
}