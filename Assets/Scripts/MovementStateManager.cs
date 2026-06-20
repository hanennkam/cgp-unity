using UnityEngine;
using Cinemachine;

public class MovementStateManager : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 3f;
    public float walkBackSpeed = 2f;
    public float runSpeed = 7f;
    public float runBackSpeed = 5f;
    public float crouchSpeed = 1.5f;
    public float crouchBackSpeed = 1f;

    [Header("Jump & Gravity")]
    public float jumpForce = 4f;
    public float gravity = -9.81f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Crouch Settings")]
    public float crouchHeight = 1f;
    public float standingHeight = 2f;
    public Vector3 crouchCenter = new Vector3(0f, 0.5f, 0f);
    public Vector3 standingCenter = new Vector3(0f, 1f, 0f);

    [Header("References")]
    public CinemachineVirtualCamera virtualCamera;
    public Transform cameraFollowTarget;

    [HideInInspector] public CharacterController controller;
    [HideInInspector] public Animator animator;
    [HideInInspector] public Vector3 moveDirection;
    [HideInInspector] public Vector3 velocity;
    [HideInInspector] public bool isGrounded;
    [HideInInspector] public float currentSpeed;
    [HideInInspector] public bool isCrouching;
    [HideInInspector] public bool isRunning;
    [HideInInspector] public float horizontalInput;
    [HideInInspector] public float verticalInput;
    [HideInInspector] public bool jumpPressed;

    public MovementBaseState currentState;
    public IdleState idleState = new IdleState();
    public WalkState walkState = new WalkState();
    public RunState runState = new RunState();
    public CrouchState crouchState = new CrouchState();

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        if (groundCheck == null)
        {
            GameObject gc = new GameObject("GroundCheck");
            gc.transform.SetParent(transform);
            gc.transform.localPosition = new Vector3(0f, -0.9f, 0f);
            groundCheck = gc.transform;
        }

        if (virtualCamera != null && cameraFollowTarget != null)
        {
            virtualCamera.Follow = cameraFollowTarget;
            virtualCamera.LookAt = cameraFollowTarget;
        }

        currentState = idleState;
        currentState.EnterState(this);
    }

    void Update()
    {
        GetInput();
        CheckGround();
        ApplyGravity();

        currentState.UpdateState(this);
    }

    void GetInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        isRunning = Input.GetKey(KeyCode.LeftShift);
        isCrouching = Input.GetKey(KeyCode.LeftControl);
        jumpPressed = Input.GetButtonDown("Jump");
    }

    void CheckGround()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }
    }

    void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    public void SwitchState(MovementBaseState newState)
    {
        currentState.ExitState(this);
        currentState = newState;
        currentState.EnterState(this);
    }

    public void MovePlayer(float speed, float backSpeed)
    {
        Vector3 move = transform.right * horizontalInput + transform.forward * verticalInput;
        float targetSpeed = verticalInput >= 0 ? speed : backSpeed;
        controller.Move(move.normalized * targetSpeed * Time.deltaTime);
        currentSpeed = targetSpeed;
    }

    public void SetCrouchParameters(bool crouching)
    {
        controller.height = crouching ? crouchHeight : standingHeight;
        controller.center = crouching ? crouchCenter : standingCenter;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}