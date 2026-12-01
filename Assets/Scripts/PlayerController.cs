using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Animator playerAnimator;
    private float horizontalInput;
    private float verticalInput;
    private float rotationDelta;
    private bool jumpInput;
    [SerializeField] private float moveSpeed = 6.0f;
    [SerializeField] private float rotationSpeed = 180.0F;
    [SerializeField] private float jumpForce;
    [SerializeField] private float raycastLength;
    [SerializeField] private float raycastOffset;
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private float jumpCooldown = 0.5f;
    private Vector3 raycastOrigin;
    private Vector3 movementVector = Vector3.zero;
    private Rigidbody rb;
    private bool isGrounded;
    private float moveAmount;
    private float lastJumpTime;

    private void Start()
    {
        InitializeComponents();
    }

    private void Update()
    {
        CheckGrounded();
        GetInputs();
        JumpPlayer();
        UpdateAnimations();
    }

    private void FixedUpdate()
    {
        HandleMovement();      
    }

    private void CheckGrounded()
    {
        raycastOrigin = transform.position + Vector3.up * raycastOffset;
        isGrounded = Physics.SphereCast(raycastOrigin, 0.3f, Vector3.down, out RaycastHit hit, raycastLength, ~0, QueryTriggerInteraction.Ignore);
    }


    private void GetInputs()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        jumpInput = Input.GetKeyDown(KeyCode.Space);
        moveAmount = Mathf.Clamp01(Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput));
    }

    private void HandleMovement()
    {
            RotatePlayer();
            MovePlayer();
        if (isGrounded)
        {
        }
    }

    private void InitializeComponents()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        playerAnimator = gameObject.GetComponent<Animator>();
        raycastOrigin = transform.position;
    }

    private void JumpPlayer()
    {
        if (jumpInput && isGrounded && Time.time - lastJumpTime > jumpCooldown)
        {
            lastJumpTime = Time.time;
            isGrounded = false;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(0, jumpForce, 0);
            audioManager.PlayJumpSoud();
        }
    }

    private void MovePlayer()
    {
        movementVector = new Vector3(0, rb.linearVelocity.y, verticalInput * moveSpeed);
        movementVector = transform.TransformDirection(movementVector);
        rb.linearVelocity = movementVector;
    }

   
    private void RotatePlayer()
    {
        rotationDelta = horizontalInput * rotationSpeed * Time.deltaTime;
        transform.Rotate(Vector3.up, rotationDelta);
    }

    private void UpdateAnimations()
    {
        playerAnimator.SetFloat("Speed", moveAmount);
        playerAnimator.SetBool("IsJumping", !isGrounded);
    }

    public void SetPlayerInactive()
    {
        gameObject.SetActive(false);
    }
}