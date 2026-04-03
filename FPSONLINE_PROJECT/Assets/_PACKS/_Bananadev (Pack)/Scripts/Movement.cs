using Photon.Pun;
using UnityEngine;

public class Movement : MonoBehaviourPun
{
    [Header("Movement")]
    public float walkSpeed = 10f;
    public float sprintSpeed = 15f;
    public float maxVelocityChange = 12f;

    [Header("Jumping")]
    public float jumpForce = 12f;
    public float extraGravity = 3f;

    private Vector2 input;
    private Rigidbody rb;
    private bool isGrounded;
    private bool isSprinting;

    private AnimationSyncer animationSyncer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animationSyncer = GetComponent<AnimationSyncer>();
    }

    void Update()
    {
        if (!photonView.IsMine)
        {
            return;
        }

        bool blockInput = (ChatManager.Instance != null && ChatManager.Instance.IsChatInputActive)
            || (PlayerSetup.Instance != null && PlayerSetup.Instance.IsGameBlocked);

        if (blockInput)
        {
            input = Vector2.zero;
            animationSyncer.horizontal = 0f;
            animationSyncer.vertical = 0f;
            isSprinting = false;
            return;
        }

        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        animationSyncer.horizontal = input.x;
        animationSyncer.vertical = input.y;

        isSprinting = Input.GetKey(KeyCode.LeftShift);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            photonView.RPC("RPC_PlayJump", RpcTarget.Others);
        }
        else
        {
            rb.AddForce(Vector3.down * extraGravity, ForceMode.Acceleration);
        }
    }

    void FixedUpdate()
    {
        if (!photonView.IsMine)
        {
            return;
        }

        rb.AddForce(CalculateMovement(), ForceMode.VelocityChange);
        isGrounded = false;
    }

    Vector3 CalculateMovement()
    {
        float speedToUse = isSprinting ? sprintSpeed : walkSpeed;
        Vector3 targetVelocity = transform.TransformDirection(new Vector3(input.x, 0f, input.y)) * speedToUse;
        Vector3 velocityChange = targetVelocity - rb.linearVelocity;

        velocityChange.x = Mathf.Clamp(velocityChange.x, -maxVelocityChange, maxVelocityChange);
        velocityChange.z = Mathf.Clamp(velocityChange.z, -maxVelocityChange, maxVelocityChange);
        velocityChange.y = 0f;

        return velocityChange;
    }

    void OnCollisionStay(Collision collision)
    {
        isGrounded = true;
    }
}
