using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float yOffset = -1f;
    public float smoothSpeed = 5f;

    private float fixedX;

    void Start()
    {
        fixedX = transform.position.x;
    }

    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 targetPosition = new Vector3(
            fixedX,
            target.position.y + yOffset,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.unscaledDeltaTime
        );
    }
}