using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Скорость движения, поворота и зума")]
    public float moveSpeed = 12f;
    public float zoomSpeed = 0.05f;
    public float rotateSpeed = 90f;
    public float mouseRotateSensitivity = 0.25f;

    [Header("Ограничения (чтобы не улететь с карты)")]
    public float minHeight = 5f;
    public float maxHeight = 25f;
    public float minX = -22f;
    public float maxX = 22f;
    public float minZ = -28f;
    public float maxZ = 15f;

    void Update()
    {
        HandleMovement();
        HandleRotation();
        HandleZoom();
    }

    void HandleMovement()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        float h = 0f;
        float v = 0f;

        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) h += 1f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) h -= 1f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) v += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v -= 1f;

        if (h == 0f && v == 0f) return;

        // Едем параллельно земле в ту сторону, куда сейчас смотрит камера
        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 move = (forward * v + right * h).normalized * moveSpeed * Time.deltaTime;
        Vector3 pos = transform.position + move;

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        transform.position = pos;
    }

    void HandleRotation()
    {
        float yaw = 0f;

        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.qKey.isPressed) yaw -= rotateSpeed * Time.deltaTime;
            if (kb.eKey.isPressed) yaw += rotateSpeed * Time.deltaTime;
        }

        var mouse = Mouse.current;
        if (mouse != null && mouse.rightButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();
            yaw += delta.x * mouseRotateSensitivity;
        }

        if (Mathf.Abs(yaw) > 0.001f)
        {
            // Крутимся вокруг той точки земли, куда сейчас смотрим
            Ray ray = new Ray(transform.position, transform.forward);
            Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
            if (groundPlane.Raycast(ray, out float enter))
            {
                Vector3 pivot = ray.GetPoint(enter);
                transform.RotateAround(pivot, Vector3.up, yaw);
            }
        }
    }

    void HandleZoom()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        float rawScroll = mouse.scroll.ReadValue().y;
        if (Mathf.Abs(rawScroll) < 0.01f) return;

        float clampedScroll = Mathf.Clamp(rawScroll, -40f, 40f);
        Vector3 nextPos = transform.position + transform.forward * (clampedScroll * zoomSpeed);

        if (nextPos.y >= minHeight && nextPos.y <= maxHeight)
        {
            transform.position = nextPos;
        }
    }
}