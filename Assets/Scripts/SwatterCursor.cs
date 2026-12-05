using UnityEngine;
using UnityEngine.InputSystem;

public class SwatterCursor : MonoBehaviour
{
    [SerializeField] private RectTransform cursorImage;
    [SerializeField] private float swingAngle = 35f;   
    [SerializeField] private float swingDuration = 0.12f;

    private float swingTimer;

    private void Awake()
    {
        Cursor.visible = false;                 
        Cursor.lockState = CursorLockMode.None;
    }

    private void OnDisable()
    {
        Cursor.visible = true;                  }

    private void Update()
    {
        Vector2 mousePos = Mouse.current != null
            ? Mouse.current.position.ReadValue()
            : (Vector2)Input.mousePosition;

        cursorImage.position = mousePos;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            swingTimer = swingDuration;

        if (swingTimer > 0f)
        {
            swingTimer -= Time.unscaledDeltaTime;
            float t = 1f - Mathf.Clamp01(swingTimer / swingDuration); // 0 → 1
            float angle = Mathf.Sin(t * Mathf.PI) * swingAngle;
            cursorImage.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
        else
        {
            cursorImage.localRotation = Quaternion.identity;
        }
    }
}