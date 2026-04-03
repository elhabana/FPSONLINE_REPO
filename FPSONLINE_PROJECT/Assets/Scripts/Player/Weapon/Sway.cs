using UnityEngine;

public class Sway : MonoBehaviour
{
    public float swayClamp = 0.09f;
    public float smoothing = 3f;
    public float recoilPositionReturnSpeed = 12f;
    public float recoilRotationReturnSpeed = 14f;

    private Vector3 origin;
    private Quaternion originRotation;
    private Vector3 recoilPositionOffset;
    private Vector3 recoilRotationOffset;

    private void Start()
    {
        origin = transform.localPosition;
        originRotation = transform.localRotation;
    }

    public void ApplyRecoil(Vector3 positionKick, Vector3 rotationKick)
    {
        recoilPositionOffset += positionKick;
        recoilRotationOffset += rotationKick;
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

        Vector3 targetPosition = new Vector3(-input.x, -input.y, 0f);
        Vector3 finalPosition = targetPosition + origin + recoilPositionOffset;

        transform.localPosition = Vector3.Lerp(transform.localPosition, finalPosition, Time.deltaTime * smoothing);
        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            originRotation * Quaternion.Euler(recoilRotationOffset),
            Time.deltaTime * recoilRotationReturnSpeed);

        recoilPositionOffset = Vector3.Lerp(recoilPositionOffset, Vector3.zero, Time.deltaTime * recoilPositionReturnSpeed);
        recoilRotationOffset = Vector3.Lerp(recoilRotationOffset, Vector3.zero, Time.deltaTime * recoilRotationReturnSpeed);
    }
}
