using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
 [Header("Target")]
    public Transform player;

    [Header("Follow")]
    public Vector3 offset = new Vector3(0, 1.5f, -10f);
    public float smoothTime = 0.08f;
    private Vector3 velocity;

    [Header("Zoom")]
    public Camera cam;
    public float zoomInSize = 5f;
    public float zoomOutSize = 6.5f;
    public float zoomSpeed = 2f;

    void Start()
    {
        if (cam == null)
            cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (player == null) return;

        // --- Smooth follow (core feel)
        Vector3 targetPosition = player.position + offset;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );

        // --- Simple movement-based zoom
        float input = Input.GetAxisRaw("Horizontal");
        float targetZoom = Mathf.Abs(input) > 0.1f ? zoomOutSize : zoomInSize;

        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            targetZoom,
            Time.deltaTime * zoomSpeed
        );
    }
}
