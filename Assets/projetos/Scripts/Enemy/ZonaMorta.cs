using UnityEngine;

public class ZonaMorta : MonoBehaviour
{   
    
    private Collider lakeCollider;
    GameObject water;
    private float distanciaSegura = 5f;

    void Awake()
    {
        
    }

    void Start()
    {
        water = GameObject.FindWithTag("water");
        if (lakeCollider == null) return;
        lakeCollider = water.GetComponent<Collider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public bool EstaProximoDoLago(Vector3 posicao)
    {
        if(lakeCollider == null) return false;

        Vector3 pontoProximo = lakeCollider.ClosestPoint(posicao);

        Vector3 distancia = posicao - pontoProximo;
        distancia.y = 0f;

        return distancia.magnitude <= distanciaSegura;
    }
    public Vector3 DirecaoFuga(Vector3 posicao)
    {
        if(lakeCollider == null) return Vector3.zero;

        Vector3 pontoProximo = lakeCollider.ClosestPoint(posicao);

        Vector3 direcao = posicao - pontoProximo;

        direcao.y = 0f;

        return direcao.normalized;
    }
}
