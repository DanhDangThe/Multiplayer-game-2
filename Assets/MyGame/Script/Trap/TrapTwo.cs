using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapTwo : MonoBehaviour
{
    public GameObject trap;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player chạm trap!");

          trap.SetActive(false);
        }
    }
}
