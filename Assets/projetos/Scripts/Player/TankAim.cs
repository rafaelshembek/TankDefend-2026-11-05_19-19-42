using UnityEngine;
using UnityEngine.InputSystem;

public class TankAim : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera mainCamera;

    [Header("Aim Settings")]
    [SerializeField] private float rotationSpeed = 180f;


    void Start()
    {
        
    }
    void Update()
    {
         AimTurret();   
    }
    private void AimTurret()
    {
        if (Mouse.current == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray,out RaycastHit hit, Mathf.Infinity))
        {

            Debug.DrawLine(transform.position, hit.point, Color.red);
            Vector3 direction = hit.point - transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f) return;

            Vector3 localDir = transform.parent != null ? transform.parent.InverseTransformDirection(direction) : direction;
            localDir.y = 0f;

            Quaternion targetRotation = Quaternion.LookRotation(localDir);

            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
        
    }
}
