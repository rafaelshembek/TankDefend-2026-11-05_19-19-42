using UnityEngine;

public class EnemyAim : MonoBehaviour
{
    [Header("Target")]
    private Transform jogador;
    [SerializeField] private Transform origemRaio;
    [SerializeField] private LayerMask layerObstaculo;
    [SerializeField] private bool estouVendoPlayer;
    [SerializeField] private float anguloVisao = 120f;
    [SerializeField] private float distanciaDeVisao = 100f;

    Vector3 direcao;
    float distancia;

    [Header("Investigation")]
    [SerializeField] private float investigationAngle = 60f;
    [SerializeField] private float investigationSpeed = 90f;
    private Quaternion initialRotation;
    private bool investigating;
    private float currentInvestigationAngle;
    private int investigationDireciton = 1;
    [Header("Aim Settings")]
    [SerializeField] private float rotationSpeed = 180f;

    public float AnguloVisao => anguloVisao;
    public float DistanciaDeVisao => distanciaDeVisao;

    void Awake()
    {
        initialRotation = transform.localRotation;

        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            jogador = playerObject.transform;
        }
    }

    void Start()
    {
        distanciaDeVisao = 100f;
        if(origemRaio == null)
        {
            Debug.Log($"Sem a referencia da origem do raio");
            return;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (investigating)
        {
            Investigate();
            return;
        }
        AimPlayer();

        if (estouVendoPlayer)
        {
            Debug.Log($"Dentro do campo de Visão");
            Vector3 localDir = transform.parent != null ? transform.parent.InverseTransformDirection(direcao) : direcao;
            localDir.y = 0f;
            Quaternion rot = Quaternion.LookRotation(localDir);
                transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation,
                rot,
                rotationSpeed * Time.deltaTime
            );   
        }
    }
    private void AimPlayer()
    {
        if (jogador == null) return;

        direcao = (jogador.position - transform.position).normalized;


        float dot = Vector3.Dot(transform.forward, direcao);

        float limitesDeAngulo = Mathf.Cos((anguloVisao / 2f) * Mathf.Deg2Rad);

        distancia = Vector3.Distance(transform.position, jogador.position);

        
        if ( dot > limitesDeAngulo && distancia <= distanciaDeVisao)
        {
            estouVendoPlayer = true;
            DetectarObstaculo();
        }
        else
        {
            estouVendoPlayer = false;
        }



    }
    private void DetectarObstaculo()
    {
        RaycastHit hit;

         if (Physics.Raycast(transform.position, direcao,out hit, Mathf.Infinity, layerObstaculo))
        {
            Debug.Log($"{hit.transform.name}");
            estouVendoPlayer = false;
            Debug.DrawRay(origemRaio.position, hit.point - origemRaio.position,Color.red);
        }
        else
        {
            Debug.DrawRay(transform.position, transform.position + transform.forward * distancia,Color.green);
        }
    }
    private void Investigate()
    {
        currentInvestigationAngle += investigationDireciton * investigationSpeed * Time.deltaTime;

        currentInvestigationAngle = Mathf.Clamp(currentInvestigationAngle, -investigationAngle, investigationAngle);

        transform.localRotation = initialRotation * Quaternion.Euler(0f, currentInvestigationAngle,0f);

        if (currentInvestigationAngle >= investigationAngle)
        {
            investigationDireciton = -1;
        }else if (currentInvestigationAngle <= -investigationAngle)
        {
            investigationDireciton = 1;
        }
    }
    public void StartInvestigation()
    {
        investigating = true;
        currentInvestigationAngle = 0f;
        investigationDireciton = 1;
    }
    public void StopInvestigation()
    {
        investigating = false;
        currentInvestigationAngle = 0f;
        transform.localRotation = initialRotation;
    }
    public bool IsAimingAtPlayer(float tolerance)
    {


        Vector3 direction = jogador.position - transform.position;
        direction.y = 0f;
        float angle = Vector3.Angle(transform.forward, direction);

        return angle <= tolerance;
    }
}
