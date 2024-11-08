using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;

    private void LateUpdate()
    {
        Vector3 targetPosition = target.position;
        targetPosition.x = 0f;
        // targetPosition.y = Mathf.Max(transform.position.y, 0f);
        if (targetPosition.y < 0)
            targetPosition.y = 0f;
        targetPosition.z = transform.position.z;
        
        transform.position = targetPosition;
    }
}
