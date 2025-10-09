using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapOne : MonoBehaviour
{
    [Tooltip("Total travel distance on X axis (units).")]
    public float distance = 4f;

    [Tooltip("Speed in units per second.")]
    public float speed = 2f;

    [Tooltip("Move in local space (true) or world space (false).")]
    public bool localSpace = true;

    private Vector3 startPos;

    private void Awake()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        // PingPong value goes 0..distance..0
        float t = Mathf.PingPong(Time.time * speed, distance);
        Vector3 offset = new Vector3(t - distance / 2f, 0f, 0f); // center around start
        if (localSpace)
            transform.localPosition = startPos + offset;
        else
            transform.position = startPos + offset;
    }
}
