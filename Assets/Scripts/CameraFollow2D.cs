using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [Header("Cam Follow Settings")]
    public Transform target;
    public float smoothSpeed = 4f;

    [Header("Initial Camera bounds")]
    // 12 - (17.78/2) = 3.11
    public float minX = -3.11f;
    public float maxX = 3.11f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LateUpdate()
    {
        if (target == null) return;
        float clampedX = Mathf.Clamp(target.position.x, minX, maxX);
        Vector3 desiredPos = new Vector3(clampedX, transform.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed);
    }
}
