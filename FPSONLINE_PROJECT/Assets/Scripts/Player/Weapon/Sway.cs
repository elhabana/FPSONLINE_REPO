using UnityEngine;

public class Sway : MonoBehaviour
{
    public float swayClamp = 0.09f;
    public float smoothing = 3f;
    public float recoilPositionReturnSpeed = 12f;
    public float recoilPositionFollowSpeed = 18f;
    public float recoilRotationReturnSpeed = 14f;

    private Vector3 origin;
    private Quaternion originRotation;

    private Vector3 recoilPositionTarget;
    private Vector3 recoilPositionCurrent;
    private Vector3 recoilRotationOffset;
    private bool isRecoilHeld;

    private void Start()
    {
        origin = transform.localPosition;
        originRotation = transform.localRotation;
    }

    public void SetRecoilHeld(bool isHeld)
    {
        isRecoilHeld = isHeld;
    }

    public void ConfigureRecoil(float positionReturnSpeed, float positionFollowSpeed)
    {
        recoilPositionReturnSpeed = Mathf.Max(0.01f, positionReturnSpeed);
        recoilPositionFollowSpeed = Mathf.Max(0.01f, positionFollowSpeed);
    }

    public void ApplyRecoil(Vector3 positionKick, Vector3 rotationKick)
    {
        recoilPositionTarget += positionKick;
        recoilRotationOffset += rotationKick;
    }

    private void OnDisable()
    {
        isRecoilHeld = false;
        recoilPositionTarget = Vector3.zero;
        recoilPositionCurrent = Vector3.zero;
        recoilRotationOffset = Vector3.zero;
        transform.localPosition = origin;
        transform.localRotation = originRotation;
    }

    private void Update()
    {
        if (ChatManager.Instance != null && ChatManager.Instance.IsChatInputActive)
        {
            return;
        }

        Vector2 input = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
        input.x = Mathf.Clamp(input.x * swayClamp, -swayClamp, swayClamp);
        input.y = Mathf.Clamp(input.y * swayClamp, -swayClamp, swayClamp);

        Vector3 swayOffset = new Vector3(-input.x, -input.y, 0f);

        if (!isRecoilHeld)
        {
            recoilPositionTarget = Vector3.Lerp(
                recoilPositionTarget,
                Vector3.zero,
                Time.deltaTime * recoilPositionReturnSpeed);
        }

        recoilPositionCurrent = Vector3.Lerp(
            recoilPositionCurrent,
            recoilPositionTarget,
            Time.deltaTime * recoilPositionFollowSpeed);

        Vector3 finalPosition = origin + swayOffset + recoilPositionCurrent;

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            finalPosition,
            Time.deltaTime * smoothing);

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            originRotation * Quaternion.Euler(recoilRotationOffset),
            Time.deltaTime * recoilRotationReturnSpeed);

        recoilRotationOffset = Vector3.Lerp(
            recoilRotationOffset,
            Vector3.zero,
            Time.deltaTime * recoilRotationReturnSpeed);
    }
}
