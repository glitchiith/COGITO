using System;
using UnityEngine;

public class CameraScript : MonoBehaviour{

    public Transform player;
    Vector3 offset = new Vector3(-10,4,-10);
    public Vector3 velocity = new Vector3(0,0,0);
    //public float damptime = 0.5f;
    public float minCameraSize = 5f;
    public float cameraEdgeBuffer = 1f;
    public float camDampTime = 7f;
    Vector3 camVelocity;
    float orthographicSizeVelocity = 0f;
    public float rotateVelocity;
    void Start()
    {
        offset = transform.position - player.position;    
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = Vector3.SmoothDamp(current: transform.position, target: player.position+offset,currentVelocity: ref camVelocity, smoothTime: camDampTime);//player.position + offset;
        setRequiredSize();
    }
    Vector3 PlayerPos = new Vector3();
    void setRequiredSize()
    {
        float size = minCameraSize-cameraEdgeBuffer;
        //player position in local Coordinates of camera
        //other items like enemies can also be added here so the camera adjusts to view them
        PlayerPos = transform.InverseTransformPoint(player.position);
        // for orthographic camera
        size = Math.Max(size, Math.Abs(PlayerPos.y));
        size = Math.Max(size, Math.Abs(PlayerPos.x)/Camera.main.aspect);
        Camera.main.orthographicSize = Mathf.SmoothDamp(Camera.main.orthographicSize,size + cameraEdgeBuffer, ref orthographicSizeVelocity, camDampTime);
    }

}