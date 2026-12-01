using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyAI : MonoBehaviour
{

    [Header("Target")]
    private Transform jogador;
    private EnemySpawner way;
    private MapLimits mapaObject;
    [SerializeField] private EnemyDate enemyDate;

    [Header("IA State")]
    [SerializeField] private EnemyState currentState = EnemyState.Patrol;

    private EnemyShooting enemyShooting;

    private EnemyAim EnemyAim;

    [SerializeField] private ZonaMorta zonaMorta;


    [Header("Dodge")]
    [SerializeField] private float dodgeDetectionRandius = 5f;
    [SerializeField] private float dodgetSpeed = 8f;
    private int dodgeDireciton;
    private bool isDodgeing;
    [SerializeField] private float dodgeCooldown = 5f;

    private float nextDodgeTime;
    private bool projectileNearby;

    [Header("Combat")]
    [SerializeField] private float stoppingDistance = 3f;
    [SerializeField] private float enterAttackDistance = 3.5f;
    [SerializeField] private float exiteAttackDistance = 5f;
    [SerializeField] private float retreatDistancia = 4.5f;
    [SerializeField] private float safeDistance = 3.5f;
    
    [Header("Detection")]
    [SerializeField] private float detectionDistancia = 10f;
    [SerializeField] private float visionAngle = 90f;

    [Header("Search")]
    [SerializeField] private Vector3 lastKnownPosition;
    private float timeLastRate = 2f;
    private float nextTimeLastPostion;
    [SerializeField] private float searchDuration = 5f;

    private float searchTimer;
    private bool playerDetected;

    [Header("Patrol")]

    private float patrolDistance = 1f;
    [SerializeField] private int currentPatrolIndex;

    [SerializeField] private LayerMask obstacleLayer;

    private Rigidbody rb;

    [SerializeField] private float limitX;
    [SerializeField] private float limitZ;
    [SerializeField] private Vector3 randomPatrolTarget;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        mapaObject = GetComponent<MapLimits>();
        GameObject playerObject = GameObject.FindWithTag("Player");

        GameObject wayObject = GameObject.FindWithTag("GameSystems");
        way = wayObject.GetComponent<EnemySpawner>();

        if (playerObject != null)
        {
            jogador = playerObject.transform;
        }


        enemyShooting = GetComponent<EnemyShooting>();
        EnemyAim = GetComponentInChildren<EnemyAim>();
    }
    void Start()
    {
        if (enemyDate == null) return;

        if (EnemyAim == null)
        {
             Debug.Log($"Sem a referencia da origem do EnemyAim.cs");
            return;
        }
        GenerateRandomPatrol();
    }
    void FixedUpdate()
    {
        if (zonaMorta != null && zonaMorta.EstaProximoDoLago(rb.position))
        {
            Vector3 fuga = zonaMorta.DirecaoFuga(rb.position);

            if (fuga.sqrMagnitude > 0.0001f)
            {
                Quaternion rotationAlvo = Quaternion.LookRotation(fuga);

                rb.MoveRotation(
                    Quaternion.RotateTowards(
                        rb.rotation,
                        rotationAlvo,
                        enemyDate.SpeedRotation * Time.fixedDeltaTime
                    )
                );

                // Movimentar o inimigo para longe do lago
                rb.MovePosition(
                    rb.position + fuga * enemyDate.Speed * Time.fixedDeltaTime
                );
            }
            return;
        }

        if (projectileNearby)
        {
            DodgeProjectile();
            return;
        }
        switch (currentState)
        {
            case EnemyState.Idle:
                break;
            case EnemyState.Patrol:
                Patrol();
                break;
            case EnemyState.Chase:
                ChosePlayer();
                break;
            case EnemyState.Attack:
                if (EnemyAim.IsAimingAtPlayer(5))
                {
                    enemyShooting.TryShoot();
                }
                break;
            case EnemyState.Search:
                searchTimer += Time.fixedDeltaTime;

                SearchPosition();
                break;
            case EnemyState.Retreat:
                RetreatPlayer();
                break;
        }
    }

    void Update()
    {

       DetectPlayer();
       DetectProjectile();
       UpdateState();
    }
    private void GenerateRandomPatrol()
    {
        // mostrando no console a largura do Terrain em X e Z
        limitX = Random.Range(mapaObject.Limites.min.x, mapaObject.Limites.max.x);

        limitZ = Random.Range(mapaObject.Limites.min.z, mapaObject.Limites.max.z);

        randomPatrolTarget = new Vector3(
            limitX,
            rb.position.y,
            limitZ
        );
    }
    
    private void DetectPlayer()
    {
        float distancia = Vector3.Distance(transform.position, jogador.position);

        Vector3 directionPlayer = jogador.position - transform.position;

        float angle = Vector3.Angle(transform.forward, directionPlayer);

        bool insideVision = angle <= visionAngle / 2;

        playerDetected = distancia <= EnemyAim.DistanciaDeVisao && insideVision && CanSeePlayer();

        if (playerDetected)
        {
            lastKnownPosition = jogador.position;
            // if (Time.time < nextTimeLastPostion) return;
            // nextTimeLastPostion = Time.time + timeLastRate;
            // Debug.Log($"Player detectado!");
        }
    }
    private void ChosePlayer()
    {
        Vector3 direction = jogador.position - rb.position;
        direction.y = 0f;

        float distancia = direction.magnitude;

        direction.Normalize();

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        Quaternion newRotation = Quaternion.RotateTowards(
            rb.rotation,
            targetRotation,
            enemyDate.SpeedRotation * Time.fixedDeltaTime
        );
        rb.MoveRotation(newRotation);

        if (distancia <= stoppingDistance) return;

        Vector3 movement = direction * enemyDate.Speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);
    }
    private void SearchPosition()
    {
        Vector3 direction = lastKnownPosition - rb.position;
        direction.y =0f;

        float distance = direction.magnitude;
        direction.Normalize();

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        Quaternion newRotation = Quaternion.RotateTowards(
            rb.rotation,
            targetRotation,
            enemyDate.SpeedRotation * Time.fixedDeltaTime
        );

        rb.MoveRotation(newRotation);

        if (distance <= 1f) return;

        Vector3 movement = direction * enemyDate.Speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);
    }
    private void Patrol()
    {
        
        // Transform targetPoint = way.Points[currentPatrolIndex];

        Vector3 direciton = randomPatrolTarget - rb.position;
        direciton.y =0f;

        float distance = direciton.magnitude;

        if (distance <= patrolDistance)
        {
            GenerateRandomPatrol();
            return;
        }

        direciton.Normalize();


        if (direciton != Vector3.zero)
        {            
            Quaternion targetRotation = Quaternion.LookRotation(direciton);
            Quaternion newRotation = Quaternion.RotateTowards(
                rb.rotation,
                targetRotation,
                enemyDate.SpeedRotation * Time.fixedDeltaTime
            );
            rb.MoveRotation(newRotation);
        }


        if (distance <= patrolDistance)
        {
            currentPatrolIndex++;
            if (currentPatrolIndex >= way.Points.Length)
            {
                currentPatrolIndex = 0;
            }
            return;
        }

        Vector3 movement = direciton * enemyDate.Speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);

    }
    private void UpdateState()
    {
        float distance = Vector3.Distance(
            transform.position,
            jogador.position
        );

        switch (currentState)
        {
            case EnemyState.Idle:
                if (playerDetected)
                {
                    currentState = EnemyState.Chase;
                }
                break;
            case EnemyState.Patrol:
                if (playerDetected)
                {
                    currentState = EnemyState.Chase;
                }
                break;
            case EnemyState.Chase:
                if (!playerDetected)
                {
                    StartSearch();
                    EnemyAim.StartInvestigation();
                    currentState = EnemyState.Search;
                }
                else if (distance <= enterAttackDistance)
                {
                    currentState = EnemyState.Attack;
                }
                break;
            case EnemyState.Attack:
                if (!playerDetected)
                {
                    currentState = EnemyState.Search;
                }
                else if(distance <= retreatDistancia)
                {
                    currentState = EnemyState.Retreat;
                }
                else if(distance > exiteAttackDistance)
                {
                    currentState = EnemyState.Chase;
                }
                break;
            case EnemyState.Search:
                if (playerDetected)
                {
                    EnemyAim.StopInvestigation();
                    currentState = EnemyState.Chase;
                }
                else if(searchTimer >= searchDuration)
                {
                    EnemyAim.StopInvestigation();
                    currentState = EnemyState.Patrol;
                }
                break;
            case EnemyState.Retreat:
                if (!playerDetected)
                {
                    StartSearch();
                    EnemyAim.StartInvestigation();
                    currentState = EnemyState.Search;
                }
                else if (distance >= safeDistance)
                {
                    currentState = EnemyState.Attack;
                }
                break;
        }
    }
    private void StartSearch()
    {
        searchTimer = 0f;
    }
    private bool CanSeePlayer()
    {
        Vector3 origin = transform.position;
        Vector3 direction = jogador.position - origin;

        float distance = direction.magnitude;

        bool hitObstacle = Physics.Raycast(
            origin,
            direction.normalized,
            distance,obstacleLayer);

            return !hitObstacle;
    }
    private void RetreatPlayer()
    {
        Vector3 direction = rb.position - jogador.position;
        direction.y = 0f;
        direction.Normalize();

        Vector3 movement = direction * enemyDate.Speed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);
    }
    private void DetectProjectile()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position,dodgeDetectionRandius);
        projectileNearby = false;
        foreach (Collider hit in hits)
        {
            Projectile projectile = hit.GetComponent<Projectile>();
            
            if (projectile == null) continue;
            
            if(projectile.Owner == gameObject) continue;

            Vector3 directionToEnemy = (rb.position - hit.transform.position).normalized;

            float approach = Vector3.Dot(projectile.Velocity.normalized,directionToEnemy);

            if (approach <= 0f) return;

            
            if (!isDodgeing)
            {
                if (Time.time < nextDodgeTime)
                    continue;

                dodgeDireciton = Random.value < 0.5f ? -1 : 1;
                isDodgeing = true;

                nextDodgeTime = Time.time + dodgeCooldown;
            }
            projectileNearby = true;
            break;
        }
        if (!projectileNearby)
        {
            isDodgeing = false;
        }
    }
    private void DodgeProjectile()
    {
        Vector3 dodgeDir = transform.right * dodgeDireciton;

        Vector3 movement = dodgeDir * dodgetSpeed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionDistancia);   
    }
    void OnDrawGizmos()
    {
        if(EnemyAim == null) return;
        // linha que mede a distancia de visão
        Gizmos.color = Color.white;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * EnemyAim.DistanciaDeVisao);
        
        
        float angulo = EnemyAim.AnguloVisao;

        Vector3 esquerdo = Quaternion.Euler(0f, -angulo / 2, 0f) * transform.forward;
        Vector3 direito = Quaternion.Euler(0f, angulo / 2, 0f) * transform.forward;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + esquerdo * EnemyAim.DistanciaDeVisao);
        Gizmos.DrawLine(transform.position, transform.position + direito * EnemyAim.DistanciaDeVisao);
        
    }
}
