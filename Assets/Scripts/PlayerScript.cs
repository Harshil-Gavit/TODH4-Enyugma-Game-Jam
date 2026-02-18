using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using TMPro;

public class PlayerScript : MonoBehaviour
{


    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform cameraHandler;
    [SerializeField] DaggerScript daggerScript;
    [SerializeField] private GameObject dagger;

    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    private float sprintMultiplier = 1;
    [SerializeField] float jumpForce = 500f; 
    [SerializeField] LayerMask groundLayer;  
    [SerializeField] Transform groundCheck;  
    [SerializeField] float groundCheckDistance = 0.1f;
    
    [Header("Look")]
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float controllerSensitivity = 3f;
    [SerializeField] private float maxLookAngle = 80f;

    [Header("Input References")]
    [SerializeField] public PlayerInput playerInput;
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private InputActionReference look;
    [SerializeField] private InputActionReference sprint;
    [SerializeField] private InputActionReference daggerUsed;
    [SerializeField] private InputActionReference pauseButtonAction;
    [SerializeField] private InputActionReference interact;
    [SerializeField] private InputActionReference hintAction;
    
    [Header("UI")] 
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private GameObject hintTab;
    private static bool isGamePaused = false;
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactLayer;
    [SerializeField] private TextMeshProUGUI hintText;
    [SerializeField] private string[] hints;
    [SerializeField] int hintIndex = 0;
    
    
    
    private bool isSprinting;

    private Vector2 moveInput;
    private Vector2 lookInput;

    private float yaw;
    private float pitch;
    private Camera myCamera;

    void Start()
    {
        myCamera = Camera.main;
        // Lock & hide cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yaw = transform.eulerAngles.y;
        
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
       InputReading();
       if(!isGamePaused)
           MouseLook(); 
       HintTextDisplay();
    }

    void FixedUpdate()
    {
        // Rotate player (Y axis only)
        rb.MoveRotation(Quaternion.Euler(0f, yaw, 0f));

        PlayerMovement();
        
    }
    
    
    // ReSharper disable Unity.PerformanceAnalysis
    void InputReading()
    {
        moveInput = move.action.ReadValue<Vector2>();
        lookInput = look.action.ReadValue<Vector2>();
        isSprinting = sprint.action.IsPressed();
        sprintMultiplier = isSprinting ? 1.5f : 1f;     //Check if player is sprinting the assign value to Sprint Multiplier    

        if (daggerUsed.action.WasPressedThisFrame() && dagger.activeInHierarchy )
        {
            daggerScript.DaggerUsedStart();
        }

        if (jump.action.WasPressedThisFrame() && IsGrounded())
        {
            Debug.Log("Jump");
            rb.AddForce(Vector2.up * jumpForce, ForceMode.VelocityChange);
        }

        if (pauseButtonAction.action.WasPressedThisFrame())
        {
            if (isGamePaused)
            {
                GameResume();
            }
            else
            {
                GamePause();
            }
        }
        
        if (interact.action.WasPressedThisFrame())
        {
            TryInteract();
        }

        if (hintAction.action.IsPressed())
            hintTab.SetActive(true);
        else
            hintTab.SetActive(false);

    }
    
    void MouseLook()
    {
        float sensitivity = mouseSensitivity;
        if (look && look.action != null && look.action.activeControl != null)
        {
            if (look.action.activeControl.device is UnityEngine.InputSystem.Gamepad)
            {
                sensitivity = controllerSensitivity * Time.deltaTime;
            }
        }
        // Mouse look
        yaw += lookInput.x * sensitivity;
        pitch -= lookInput.y * sensitivity;
        pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);

        // Apply camera pitch
        cameraHandler.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    
    void PlayerMovement()
    {    
        // Movement relative to player facing
        Vector3 moveDirection = transform.forward * moveInput.y + transform.right * moveInput.x;
        
        rb.AddForce(moveDirection * (speed * sprintMultiplier), ForceMode.VelocityChange);
        
        
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector3.up * (Physics.gravity.y * 10f * Time.fixedDeltaTime);
        }
    }

    public void DisableInput()
    {
        playerInput.enabled = false;
    }

    public void EnableInput()
    {
        playerInput.enabled = true;
    }

    public void GamePause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isGamePaused = true;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void GameResume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isGamePaused = false;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }
    
    private bool IsGrounded()
        {
            RaycastHit hit;
            if (Physics.Raycast(groundCheck.position, Vector3.down, out hit, groundCheckDistance, groundLayer))
                return true;
            else
                return false;
        }
    
    
    private void TryInteract()
    {
        Ray ray = new Ray(myCamera.transform.position, myCamera.transform.forward);
        RaycastHit hit;

        if (Physics.SphereCast(ray, .5f, out hit, interactDistance, interactLayer))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            if (interactable != null)
            {
                interactable.Interact();
            }
        }
    }

    void HintTextDisplay()
    {
        hintText.text = hints[hintIndex];
    }

}