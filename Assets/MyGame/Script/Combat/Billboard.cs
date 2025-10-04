using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
    }

    void LateUpdate()
    {
        if (mainCam != null)
        {
            // Luôn nhìn về camera
            transform.LookAt(transform.position + mainCam.transform.forward);
        }
    }
}
