using UnityEngine;

public class WaterTextureScroll : MonoBehaviour
{
    [Header("Configurações da Água")]
    [SerializeField] private Renderer waterRenderer;

    [SerializeField] private Vector2 scrollSpeed = new Vector2(0.2f, 0.1f);

    private Material waterMaterial;

    private Vector2 offset;

    void Start()
    {
        waterMaterial = waterRenderer.material;
    }

    // Update is called once per frame
    void Update()
    {
        offset += scrollSpeed * Time.deltaTime;

        waterMaterial.SetTextureOffset("_BaseMap", offset);
        

    }
}
