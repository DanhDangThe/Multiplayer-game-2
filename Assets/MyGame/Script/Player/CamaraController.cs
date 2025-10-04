using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamaraController : MonoBehaviour
{
    public Transform target;      // Nhân vật cần theo dõi
    public Vector3 offset;        // Khoảng cách cố định giữa camera và nhân vật
    public float smoothSpeed = 0.125f;

    public bool followX = true;
    public bool followY = true;

    void LateUpdate()
    {
        Vector3 desiredPosition = transform.position;

        if (followX)
            desiredPosition.x = target.position.x + offset.x;

        if (followY)
            desiredPosition.y = target.position.y + offset.y;

        // Không xoay, giữ nguyên z (camera nhìn từ bên cạnh)
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
