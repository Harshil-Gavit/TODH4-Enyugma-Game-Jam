using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform cameraHandler;
    [SerializeField] DaggerScript daggerScript;
    [SerializeField] private DialogScript dialogScript;

    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    private float sprintMultiplier = 1;
    
    [Header("Look")]
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float maxLookAngle = 80f;

    [Header("Input References")]
    [SerializeField] public PlayerInput playerInput;
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference look;
    [SerializeField] private InputActionReference sprint;
    [SerializeField] private InputActionReference daggerUsed;
    [SerializeField] private InputActionReference nextLineAction;

    
    private bool isSprinting;

    private Vector2 moveInput;
    private Vector2 lookInput;

    private float yaw;
    private float pitch;

    void Start()
    {
        // Lock & hide cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yaw = transform.eulerAngles.y;
    }

    void Update()
    {
       InputReading();
       MouseLook(); 
    }

    void FixedUpdate()
    {
        // Rotate player (Y axis only)
        rb.MoveRotation(Quaternion.Euler(0f, yaw, 0f));

        PlayerMovement();
        
    }
    void InputReading()
    {
        moveInput = move.action.ReadValue<Vector2>();
        lookInput = look.action.ReadValue<Vector2>();
        isSprinting = sprint.action.IsPressed();
        sprintMultiplier = isSprinting ? 1.5f : 1f;     //Check if player is sprinting the assign value to Sprint Multiplier    

        if (daggerUsed.action.WasPressedThisFrame())
        {
            daggerScript.DaggerUsedStart();
        }
        
        if (nextLineAction.action.WasPerformedThisFrame())
        {
            dialogScript.SkipLine();
        }

    }
    
    void MouseLook()
    {
        // Mouse look
        yaw += lookInput.x * mouseSensitivity;
        pitch -= lookInput.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);

        // Apply camera pitch
        cameraHandler.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    
    void PlayerMovement()
    {    
        // Movement relative to player facing
        Vector3 moveDirection = transform.forward * moveInput.y + transform.right * moveInput.x;

        rb.AddForce(moveDirection * (speed * sprintMultiplier), ForceMode.VelocityChange);
    }

    public void DisableInput()
    {
        playerInput.enabled = false;
    }

    public void EnableInput()
    {
        playerInput.enabled = true;
    }
    

}