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

    [Header("Fall Damage")]
    public float fallDamageMinImpactSpeed = 14f;
    public float fallDamageMaxImpactSpeed = 28f;
    public int fallDamageAtMaxImpact = 100;

    private Vector2 input;
    private Rigidbody rb;
    private bool isGrounded;
    private bool isSprinting;
    private bool wasGroundedLastFrame = true;
    private float lowestAirborneVelocityY;

    private AnimationSyncer animationSyncer;
    private PlayerHealth playerHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animationSyncer = GetComponent<AnimationSyncer>();
        playerHealth = GetComponent<PlayerHealth>();
        lowestAirborneVelocityY = 0f;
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

        TrackFallDamage();
        rb.AddForce(CalculateMovement(), ForceMode.VelocityChange);
        isGrounded = false;
    }

    private void TrackFallDamage()
    {
        if (isGrounded)
        {
            if (!wasGroundedLastFrame)
            {
                TryApplyFallDamage();
            }

            lowestAirborneVelocityY = 0f;
        }
        else
        {
            if (wasGroundedLastFrame)
            {
                lowestAirborneVelocityY = rb.linearVelocity.y;
            }
            else
            {
                lowestAirborneVelocityY = Mathf.Min(lowestAirborneVelocityY, rb.linearVelocity.y);
            }
        }

        wasGroundedLastFrame = isGrounded;
    }

    private void TryApplyFallDamage()
    {
        if (playerHealth == null || playerHealth.health <= 0)
        {
            return;
        }

        float impactSpeed = -lowestAirborneVelocityY;
        if (impactSpeed < fallDamageMinImpactSpeed)
        {
            return;
        }

        float damageT = Mathf.InverseLerp(fallDamageMinImpactSpeed, fallDamageMaxImpactSpeed, impactSpeed);
        int fallDamage = Mathf.RoundToInt(damageT * fallDamageAtMaxImpact);
        if (fallDamage <= 0)
        {
            return;
        }

        playerHealth.TakeEnvironmentalDamage(fallDamage);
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
