using UnityEngine;
using UnityEngine.InputSystem;

public class TankMovement : MonoBehaviour
{
   
   [Header("Input")]
    [SerializeField] private InputActionAsset inputActions;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 100f;

    private Rigidbody rb;
    private InputActionMap playerMap;
    private InputAction moveAction;

    private Vector2 moveInput;

    void Awake()
    {
         rb = GetComponent<Rigidbody>();

        playerMap = inputActions.FindActionMap("Player");
        moveAction = playerMap.FindAction("Move");
    }

     private void OnEnable()
    {
        playerMap.Enable();
    }

    private void OnDisable()
    {
        playerMap.Disable();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
    }
     private void FixedUpdate()
    {
        MoveTank();
        RotateTank();
    }
    private void MoveTank()
    {
        Vector3 direction = rb.rotation * Vector3.forward;

        Vector3 movement = direction * moveInput.y;

        rb.MovePosition(
            rb.position +
            movement * moveSpeed * Time.fixedDeltaTime
        );
    }

    private void RotateTank()
    {
        float rotation = moveInput.x * rotationSpeed * Time.fixedDeltaTime;

        Quaternion turn = Quaternion.Euler(0f, rotation, 0f);

        rb.MoveRotation(rb.rotation * turn);
    }
}
