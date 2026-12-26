using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public static MouseLook instance;

    [Header("Settings")]
    public Vector2 clampInDegrees = new Vector2(360, 180);
    public bool lockCursor = true;
    [Space]
    private Vector2 sensitivity = new Vector2(2, 2);
    [Space]
    public Vector2 smoothing = new Vector2(3, 3);

    [Header("First Person")]
    public GameObject characterBody;

    [Header("Recoil")]
    public float recoilReturnSpeed = 16f;
    public float recoilFollowSpeed = 20f;

    private Vector2 targetDirection;
    private Vector2 targetCharacterDirection;

    private Vector2 mouseAbsolute;
    private Vector2 smoothMouse;
    private Vector2 mouseDelta;

    private Vector2 recoilTarget;
    private Vector2 recoilCurrent;

    [HideInInspector]
    public bool scoped;

    void Start()
    {
        instance = this;
        targetDirection = transform.localRotation.eulerAngles;

        if (characterBody)
        {
            targetCharacterDirection = characterBody.transform.localRotation.eulerAngles;
        }

        if (lockCursor)
        {
            LockCursor();
        }
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ApplyRecoil(float pitch, float yaw)
    {
        recoilTarget += new Vector2(yaw, pitch);
    }

    public void ConfigureRecoil(float returnSpeed, float followSpeed)
    {
        recoilReturnSpeed = Mathf.Max(0.01f, returnSpeed);
        recoilFollowSpeed = Mathf.Max(0.01f, followSpeed);
    }

    void Update()
    {
        if (ChatManager.Instance != null && ChatManager.Instance.IsChatInputActive)
        {
            return;
        }

        var targetOrientation = Quaternion.Euler(targetDirection);
        var targetCharacterOrientation = Quaternion.Euler(targetCharacterDirection);

        mouseDelta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
        mouseDelta = Vector2.Scale(mouseDelta, new Vector2(sensitivity.x * smoothing.x, sensitivity.y * smoothing.y));

        smoothMouse.x = Mathf.Lerp(smoothMouse.x, mouseDelta.x, 1f / smoothing.x);
        smoothMouse.y = Mathf.Lerp(smoothMouse.y, mouseDelta.y, 1f / smoothing.y);

        mouseAbsolute += smoothMouse;

        if (clampInDegrees.x < 360)
        {
            mouseAbsolute.x = Mathf.Clamp(mouseAbsolute.x, -clampInDegrees.x * 0.5f, clampInDegrees.x * 0.5f);
        }

        if (clampInDegrees.y < 360)
        {
            mouseAbsolute.y = Mathf.Clamp(mouseAbsolute.y, -clampInDegrees.y * 0.5f, clampInDegrees.y * 0.5f);
        }

        recoilTarget = Vector2.Lerp(recoilTarget, Vector2.zero, Time.deltaTime * recoilReturnSpeed);
        recoilCurrent = Vector2.Lerp(recoilCurrent, recoilTarget, Time.deltaTime * recoilFollowSpeed);

        Vector2 finalLook = mouseAbsolute + recoilCurrent;

        transform.localRotation = Quaternion.AngleAxis(-finalLook.y, targetOrientation * Vector3.right) * targetOrientation;

        if (characterBody)
        {
            var yRotation = Quaternion.AngleAxis(finalLook.x, Vector3.up);
            characterBody.transform.localRotation = yRotation * targetCharacterOrientation;
        }
        else
        {
            var yRotation = Quaternion.AngleAxis(finalLook.x, transform.InverseTransformDirection(Vector3.up));
            transform.localRotation *= yRotation;
        }
    }
}
