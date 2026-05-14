using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    /*
     * 工作原理：
     * 有了tank的局部z方向，然后让这个方向旋转个θ度，就是camera方向
     * 然后再确定一个模长，算出tank指向main camera的偏移向量
     * 然后摄像机的位置就是target+偏移向量，然后用线性插值做一下手感
     * 为了练习我这边不使用Transform.forward这种预设，我自己用API转
     * 接下来还要处理摄像机看向target，就是让摄像机的Z去指向target
     * LookRotation就可以实现让一个物体旋转一个值，正好让物体的Z朝向指向传入的方向
     */

    public GameObject target;
    public float cameraDistance = 5;
    public float cameraTiltDegree = 45;
    public float cameraDamp = 0.1f;
    public Vector3 cameraLookOffset_Local = Vector3.zero;

    public GameObject lookPoint_World;


    private Vector3 targetHeadDirection_World;
    private Vector3 targetHeadRight_World;
    private Vector3 cameraDirection_World;
    private Vector3 resultCameraVector_World;

    private Vector3 cameraToTargetDirection_World;
    private Quaternion resultCameraRotation_World;

    /// <summary>
    /// 处理摄像机跟随Target逻辑
    /// </summary>
    private void LateUpdate()
    {
        targetHeadDirection_World = target.transform.TransformDirection(Vector3.up);
        targetHeadRight_World = target.transform.TransformDirection(Vector3.right);

        if (!(cameraTiltDegree > 0 && cameraTiltDegree < 90))
        {
            Debug.Log("非法角度");
            cameraTiltDegree = 45;
        }

        cameraDirection_World = Quaternion.AngleAxis(-cameraTiltDegree, targetHeadRight_World) * targetHeadDirection_World;

        resultCameraVector_World = target.transform.position + (cameraDirection_World * cameraDistance);
        transform.position = Vector3.Lerp(transform.position, resultCameraVector_World, cameraDamp);

        lookPoint_World.transform.position = target.transform.position + target.transform.TransformVector(cameraLookOffset_Local);
        cameraToTargetDirection_World = (lookPoint_World.transform.position - transform.position).normalized;
        resultCameraRotation_World = Quaternion.LookRotation(cameraToTargetDirection_World, targetHeadDirection_World);
        transform.rotation = Quaternion.Slerp(transform.rotation, resultCameraRotation_World, cameraDamp);
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 40;
        GUI.Label(new Rect(10, 10, 100, 100), "cameraWorldDirection" + cameraDirection_World, style);
        //GUI.Label(new Rect(10, 210, 100, 100), "playerToTargetWorldDirection " + playerToTargetWorldDirection, style);
    }
}