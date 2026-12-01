using UnityEngine;
using UnityEngine.InputSystem;

public class TankTurret : MonoBehaviour
{

     [Header("Input")]
    [SerializeField] private InputActionAsset inputActions;

    [Header("Turret Settings")]
    [SerializeField] private float rotationSpeed = 90f;

    private InputActionMap playerMap;
    private InputAction rotateAction;

    private float rotationInput;

    private void Awake()
    {
        playerMap = inputActions.FindActionMap("Player");

        rotateAction = playerMap.FindAction("RotateTurret");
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
        rotationInput = rotateAction.ReadValue<float>();
        // RotateTurret();
    }
    private void RotateTurret()
    {
        float rotation = rotationInput * rotationSpeed * Time.fixedDeltaTime;

        transform.Rotate(0f, rotation, 0f, Space.Self);
    }
}
