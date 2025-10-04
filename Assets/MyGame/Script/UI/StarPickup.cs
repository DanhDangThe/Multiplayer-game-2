using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarPickup : MonoBehaviour
{
    [SerializeField] private int starValue = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
           
            Debug.Log("Danh");
            StarManager.Instance.AddStar(starValue);

          
            Destroy(gameObject);
        }
    }
}
