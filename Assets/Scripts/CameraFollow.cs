using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 6f, -10f);
    [SerializeField] private float smoothTime = 0.25f;

    private Vector3 velocity;

    private void LateUpdate()
    {
        Vector3 wantedPosition = target.TransformPoint(offset);
        transform.position = Vector3.SmoothDamp(transform.position, wantedPosition, ref velocity, smoothTime);
        transform.LookAt(target.position+ Vector3.up);
    }
}