using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.UIElements;

public class PlayerMovementScript : MonoBehaviour
{
    [Header("Movement Settings")]
    /// <summary>
    /// The speed at which the player moves while walking
    /// </summary>
    [SerializeField] private float walkSpeed;

    /// <summary>
    /// The acceleration applied due to gravity
    /// </summary>
    [SerializeField] private float gravity;

    [Header("References")]
    [SerializeField]
    private Transform cameraTransform;

    [SerializeField]
    private GameObject flashLight;


    /// <summary>
    /// The player's character controller
    /// </summary>
    private CharacterController characterController;

    /// <summary>
    /// The player's movement input
    /// </summary>
    private Vector2 movementInput = Vector2.zero;

    /// <summary>
    /// The working player velocity
    /// </summary>
    private Vector3 playerVelocity = Vector3.zero;

    private Vector3 moveDirection = Vector3.zero;

    private bool isAimingFlashlight = false;
    private int aimCounter = 0;

    private Animator animator;
    private string forwardSpeed = "ForwardSpeed";
    private string rightSpeed = "RightSpeed";


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializePlayer();
    }

    // Update is called once per frame
    void Update()
    {
        GetVelocity();

        GetCurrentVelocity();
        CalculateMoveDirection();
        HandleMovement();
        ApplyGravity();
        MovePlayer();
    }

    /// <summary>
    /// InitializePlayer gets the character controller component
    /// </summary>
    private void InitializePlayer()
    {
        characterController = GetComponent<CharacterController>();

        if (!characterController)
        {
            Debug.LogError($"{this.gameObject} is missing a Character Controller");
        }


        animator = GetComponentInChildren<Animator>();

        if (!animator)
        {
            Debug.LogError($"{this.gameObject} is missing an Animator");
        }
    }

    /// <summary>
    /// GetCurrentVelocity updates the playerVelocity variable to the player's current velocity
    /// </summary>
    private void GetCurrentVelocity()
    {
        playerVelocity = characterController.velocity;
    }

    /// <summary>
    /// ApplyGravity subtracts the gravity variable from the player's vertical velocity
    /// </summary>
    private void ApplyGravity()
    {
        if (!characterController.isGrounded)
        {
            playerVelocity.y = -gravity;
        }
    }

    /// <summary>
    /// CalculateMoveDirection computes the desired movement direction based on the character's input and the camera's orientation.
    /// </summary>
    private void CalculateMoveDirection()
    {
        // Calculate raw direction based on camera orientation
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        // Flatten camera vectors so looking down doesn't make the player slow down
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        moveDirection = forward * movementInput.y + right * movementInput.x;
        moveDirection.Normalize();

        if (movementInput != Vector2.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(forward);
            transform.rotation = targetRotation;
        }
    }

    /// <summary>
    /// HandleMovement changes the player velocity based on the inputs
    /// </summary>
    private void HandleMovement()
    {
        playerVelocity.x = moveDirection.x * walkSpeed;
        playerVelocity.z = moveDirection.z * walkSpeed;
    }

    /// <summary>
    /// MovePlayer applys the final velocity to the player
    /// </summary>
    private void MovePlayer()
    {
        characterController.Move(playerVelocity * Time.deltaTime);
    }

    private void GetVelocity()
    {
        Vector2 newMove = movementInput;
        newMove.Normalize();
        animator.SetFloat(forwardSpeed, newMove.y, 0.1f, Time.deltaTime);
        animator.SetFloat(rightSpeed, newMove.x, 0.1f, Time.deltaTime);

        Debug.Log($"(" + movementInput.y + ", " + movementInput.x + ")");
    }

    /// <summary>
    /// OnMove reads the player input
    /// </summary>
    /// <param name="value"></param>
    public void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    /// <summary>
    /// AimFlashlight reads the player input
    /// </summary>
    /// <param name="value"></param>
    public void AimFlashlight(InputAction.CallbackContext context)
    {
        // This counts the number of times the function gets called
        aimCounter = (aimCounter + 1) % 3;

        // If it gets called twice (mouse down) turn the flashligh on
        if (aimCounter == 2)
        {
            isAimingFlashlight = true;
            flashLight.SetActive(isAimingFlashlight);
        }
        else if (aimCounter == 0) // One more call turns the flashlight off (mouse up)
        {
            isAimingFlashlight = false;
            flashLight.SetActive(isAimingFlashlight);
        }
    }
}
