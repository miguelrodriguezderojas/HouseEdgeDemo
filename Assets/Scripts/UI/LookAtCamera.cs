using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    private Camera targetCamera;

    private void Start()
    {
        targetCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (targetCamera == null)
            return;

        Quaternion rotation = Quaternion.LookRotation(transform.position - targetCamera.transform.position);

        rotation.x = 0;
        rotation.z = 0;

        transform.rotation = rotation;
    }
}