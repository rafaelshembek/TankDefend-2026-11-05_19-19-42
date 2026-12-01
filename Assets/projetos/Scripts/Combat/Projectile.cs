using UnityEngine;

public class Projectile : MonoBehaviour
{
    
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float damage = 25f;
    public Vector3 Velocity => rb.linearVelocity;

    public GameObject Owner;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        rb.linearVelocity = transform.forward * speed;

        Destroy(gameObject, lifetime);
    }
    // Destroi A Bala ao toca no object, bala tem que esta com o Tigger marcado
    // void OnTriggerEnter(Collider other)
    // {
    //     Destroy(gameObject);
    //    Debug.Log($"Nome do object: {other.gameObject.name}");
    // }
    private void OnCollisionEnter(Collision collision)
    {
        HealthSystem health = collision.collider
            .GetComponentInParent<HealthSystem>();

        if (health != null)
        {
            health.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}
