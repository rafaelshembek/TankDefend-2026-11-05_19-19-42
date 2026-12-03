using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Referencias")]
    private Transform jogador;
    private EnemySpawner enemySpawnner;
    GameObject playerObject;
    [SerializeField] private EnemyDate enemyData;

    [Header("Configurações Enemy")]
    [SerializeField] private bool estouVendoPlayer;
    private Rigidbody rb;
    private Vector3 direction;
    [SerializeField] private LayerMask layerObstaculo;
    [SerializeField] private bool estouVendoObstaculo;
    [SerializeField] private float distancia;
    private bool recuando;
    [SerializeField] float distanciaRecuo = 3f;
    [SerializeField] float distanciaSegura = 5f;

    [Header("Search")]
    private Vector3 ultimaPosicaoConhecida;
    [SerializeField] private float durationSearch = 5f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerObject = GameObject.FindWithTag("Player");
        
    }

    void Start()
    {
            if (playerObject != null)
            {
                jogador = playerObject.transform;
            }
    }
    void FixedUpdate()
    {
        if (estouVendoPlayer)
        {
            MovementTanque();
            RotationTanque();
        }
    }
    // Update is called once per frame
    void Update()
    {
        EyesIA();

    }

    private void MovementTanque()
    {
        if(jogador == null) return;

        Vector3 direction = jogador.position - transform.position;
        direction.y = 0f;
        
        // float distancia = Vector3.Distance(transform.position, jogador.position);
        float distancia = direction.magnitude;



        if(!recuando && distancia < distanciaRecuo)
        {
            recuando = true;
        }

        if (recuando && distancia >= distanciaSegura)
        {
            recuando = false;
        }

        // para de movimentar
        if (recuando)
        {
            ReTanque();
            return;   
        }
        if (distancia <= enemyData.DistanciaAtack)
        {
            return;
        }
        
        direction.Normalize();
        rb.MovePosition(rb.position + direction * enemyData.Speed * Time.fixedDeltaTime);
    }
    private void RotationTanque()
    {
        Vector3 direction = (jogador.position - transform.position).normalized;

        direction.y = 0f;

        bool rotation = direction != Vector3.zero;
        if (rotation)
        {
            Quaternion rot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards
            (transform.rotation,
            rot,
            enemyData.SpeedRotation * Time.fixedDeltaTime);
        }
    }
    private void EyesIA()
    {
        if(jogador == null) return;

        Vector3 direction = (jogador.position - transform.position).normalized;
        float dot = Vector3.Dot(transform.forward, direction);

        float angulo = Mathf.Cos((enemyData.Angulo / 2) * Mathf.Deg2Rad);

        distancia = Vector3.Distance(transform.position, jogador.position);

        if (dot > angulo && distancia <= enemyData.DistanciaDeVisao)
        {
            estouVendoPlayer = true;
            DetectarObstaculo();
        }else
        {
            estouVendoPlayer = false;
        }

    }
    private void DetectarObstaculo()
    {
        RaycastHit hit;
        direction = (jogador.position - transform.position).normalized;

        if (Physics.Raycast(transform.position, direction, out hit,distancia,layerObstaculo))
        {
            Debug.Log($"{hit.transform.name}");
            Debug.DrawRay(transform.position,direction * distancia, Color.yellow);
            estouVendoPlayer = false;
        }else
        {
            Debug.DrawLine(transform.position, transform.position + transform.forward * enemyData.DistanciaDeVisao, Color.green);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, enemyData.DistanciaDeVisao);
        // linha que mede a distancia de visão
        Gizmos.color = Color.white;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * enemyData.DistanciaDeVisao);
        
        
        float angulo = enemyData.Angulo;

        Vector3 esquerdo = Quaternion.Euler(0f, -angulo / 2, 0f) * transform.forward;
        Vector3 direito = Quaternion.Euler(0f, angulo / 2, 0f) * transform.forward;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + esquerdo * enemyData.DistanciaDeVisao);
        Gizmos.DrawLine(transform.position, transform.position + direito * enemyData.DistanciaDeVisao);
        
    }
    private void SearchPosition()
    {
        Vector3 direction = (ultimaPosicaoConhecida - rb.position).normalized;
        direction.y = 0;

        float distance = direction.magnitude;

        Quaternion rot = Quaternion.LookRotation(direction);
        Quaternion newRotation = Quaternion.RotateTowards(
            rb.rotation,
            rot,
            enemyData.SpeedRotation * Time.fixedDeltaTime
        );

        rb.MoveRotation(
            newRotation
        );

        if (distance <= 2f) return;

        Vector3 movement = direction * enemyData.Speed * Time.fixedDeltaTime;
        rb.MovePosition(movement);
    }
    private void ReTanque()
    {
        Vector3 re = transform.position - jogador.position;

        re.y=0f;
        
        re.Normalize();

        rb.MovePosition(rb.position + re * enemyData.Speed * Time.fixedDeltaTime);
    }
}
