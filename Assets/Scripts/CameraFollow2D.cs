using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform trainLeft;
    [SerializeField] private Transform trainRight;
    [SerializeField] private float smoothTime = 0.15f;

    private Camera viewCamera;
    private float offsetX;
    private float velocityX;

    private void Start()
    {
        viewCamera = GetComponent<Camera>();

        if (player != null)
            offsetX = transform.position.x - player.position.x;
    }

    private void LateUpdate()
    {
        if (player == null || trainLeft == null || trainRight == null || viewCamera == null)
            return;

        float halfWidth = viewCamera.orthographicSize * viewCamera.aspect;
        float minX = trainLeft.position.x + halfWidth;
        float maxX = trainRight.position.x - halfWidth;

        Vector3 position = transform.position;

        if (minX <= maxX)
        {
            float targetX = Mathf.Clamp(player.position.x + offsetX, minX, maxX);
            position.x = Mathf.SmoothDamp(position.x, targetX, ref velocityX, smoothTime);
            position.x = Mathf.Clamp(position.x, minX, maxX);
        }
        else
        {
            position.x = (trainLeft.position.x + trainRight.position.x) / 2f;
        }

        transform.position = position;
    }
}