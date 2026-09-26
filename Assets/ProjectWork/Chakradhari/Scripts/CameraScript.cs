using System;
using UnityEngine;

public class CameraScript : MonoBehaviour
{

    public Transform player;
    //Rotation of Camera around the player
    public float rotateVelocity;
    public Vector3 playerPos;
    int currentPos = 0;
    float targetRot = 0f;
    float prevTargetRot = 0f;
    //public bool flipper = false;
    //public float camRotateSpeed = 10f;
    public bool shouldSwitch = false;
    public float edgeSize = 0;

    public Vector3[] offsets = new Vector3[4];
    //public Quaternion[] rotations = new Quaternion[4];
    public Vector3 velocity = new Vector3(0, 0, 0);
    //public float damptime = 0.5f;
    public float minCameraSize = 5f;
    public float cameraEdgeBuffer = 1f;
    public float camDampTime = 7f;
    Vector3 camVelocity;
    float orthographicSizeVelocity = 0f;
    public bool isGameOver = false;
    public void SetupOffsets(Vector3 offset0)
    {
        offsets[0] = offset0;
        for (int i = 1; i < 4; i++)
        {
            offsets[i] = offsets[0];
        }
        offsets[1].x = -offsets[1].x;
        offsets[2].z = -offsets[2].z;
        offsets[2].x = -offsets[2].x;
        offsets[3].z = -offsets[3].z;
        edgeSize = Vector3.Distance(offsets[0], offsets[1]);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if(isGameOver) return;
        if (shouldSwitch)
        {

            //transform.rotation = Quaternion.SlerpUnclamped(transform.rotation, rotations[currentPos], 1 - distanceLeft / edgeSize);
            float change = Time.deltaTime * rotateVelocity * ((targetRot > 0) ? 1 : -1);
            prevTargetRot = targetRot;
            targetRot -= change;
            if (prevTargetRot * targetRot < 0)
            {
                shouldSwitch = false;
                change = prevTargetRot;
            }
            transform.RotateAround(playerPos, Vector3.up, change);
        }
        else
        {
            transform.position = Vector3.SmoothDamp(current: transform.position, target: player.position + offsets[currentPos], currentVelocity: ref camVelocity, smoothTime: camDampTime);//player.position + offset;
        }
        setRequiredSize();
    }
    Vector3 PlayerPos = new Vector3();
    void setRequiredSize()
    {
        float size = minCameraSize - cameraEdgeBuffer;
        //player position in local Coordinates of camera
        //other items like enemies can also be added here so the camera adjusts to view them
        PlayerPos = transform.InverseTransformPoint(player.position);
        // for orthographic camera
        size = Math.Max(size, Math.Abs(PlayerPos.y));
        size = Math.Max(size, Math.Abs(PlayerPos.x) / Camera.main.aspect);
        Camera.main.orthographicSize = Mathf.SmoothDamp(Camera.main.orthographicSize, size + cameraEdgeBuffer, ref orthographicSizeVelocity, camDampTime);
    }
    public void FlipView(int change)
    {
        if (!shouldSwitch)
        {
            currentPos = (currentPos + change + 4) % 4;
            targetRot = -change * 90f;
            shouldSwitch = true;
            playerPos = player.position;
        }
    }
}
