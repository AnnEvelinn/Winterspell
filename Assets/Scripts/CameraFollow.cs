using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public Rigidbody2D targetRb;

    [Header("Offsets")]
    public float horizontalOffset = 0f;
    public float idleYOffset = -2.2f;       // Biases view slightly below player
    public float fallingYOffset = -4.2f;    // Extra downward view while falling
    public float lookDownKeyOffset = -3.0f; // Extra peek when holding S / DownArrow
    public float zDistance = -10f;

    [Header("Smoothing")]
    public float horizontalSmoothTime = 0.12f;
    public float upSmoothTime = 0.35f;      // Slower upward lift so top ledges don't yank view up
    public float downSmoothTime = 0.12f;    // Snappier drop so platforms below appear early

    [Header("Optional World Y Clamps")]
    public bool useBounds = false;
    public float minCamY = -20f;
    public float maxCamY = 50f;

    private Vector3 currentVelocity;

    void LateUpdate()
    {
        if (target == null) return;

        float verticalOffset = idleYOffset;

        if (targetRb != null && targetRb.linearVelocity.y < -1f)
        {
            verticalOffset = fallingYOffset;
        }

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            verticalOffset += lookDownKeyOffset;
        }

        float desiredX = target.position.x + horizontalOffset;
        float desiredY = target.position.y + verticalOffset;

        if (useBounds)
        {
            desiredY = Mathf.Clamp(desiredY, minCamY, maxCamY);
        }

        float smoothY = desiredY < transform.position.y ? downSmoothTime : upSmoothTime;

        float newX = Mathf.SmoothDamp(transform.position.x, desiredX, ref currentVelocity.x, horizontalSmoothTime);
        float newY = Mathf.SmoothDamp(transform.position.y, desiredY, ref currentVelocity.y, smoothY);

        transform.position = new Vector3(newX, newY, zDistance);
    }
}