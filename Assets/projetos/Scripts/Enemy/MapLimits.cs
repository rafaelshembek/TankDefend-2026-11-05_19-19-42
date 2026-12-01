using UnityEngine;

public class MapLimits : MonoBehaviour
{
    [Header("Referencia")]
    private Collider mapa;
    private GameObject mapObject;


    public Bounds Limites => mapa.bounds;

    void Awake()
    {
        mapObject = GameObject.FindWithTag("Ground");
        mapa = mapObject.GetComponent<Collider>();
    }
}
