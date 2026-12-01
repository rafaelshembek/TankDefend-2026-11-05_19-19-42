using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyDate enemyPrefabs;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Collider map;
    
    public Transform[] Points => spawnPoints;


    [Header("Terrain Map")]
    [SerializeField] private Terrain terrainMap;


    float limitX, limitZ;
    Vector3 randomBoundsMap;
    Renderer renderMap;
    Bounds boundsMap;
    void Awake()
    {
        map.GetComponent<Collider>();
    }

    // esse metodo ficara pela responsabilidade de pegar os limites do map Terrain para que os enemigos possa usar esses limites para spawnar sem ter que usar waypoints definidos no mapas
    private Vector3 GetRandomPointInMap()
    {
        boundsMap = map.bounds;

        Vector3 terrainPosition = terrainMap.transform.position;

        Vector3 terrainSize = terrainMap.terrainData.size;

        limitX = Random.Range(terrainPosition.x, terrainPosition.x + terrainSize.x);
        limitZ = Random.Range(terrainPosition.z, terrainPosition.z + terrainSize.z);

        return new Vector3(limitX,terrainPosition.y, limitZ);
    }
    void Start()
    {
        if(enemyPrefabs == null) return;
    }
    public void SpawnEnemy()
    {
        if (enemyPrefabs == null) return;

        if (spawnPoints.Length == 0) return;

        int randomIndex = Random.Range(0, spawnPoints.Length);

        Transform selectedPoint = spawnPoints[randomIndex];

        Vector3 spawnPos = GetRandomPointInMap();
        
        Transform enemy = Instantiate(enemyPrefabs.getPrefabs, spawnPos, selectedPoint.rotation);
       
        Renderer limitesEnemy = enemy.GetComponentInChildren<Renderer>();
        Bounds boundsEnemy = limitesEnemy.bounds;

        float alturaMapTerrain = terrainMap.SampleHeight(enemy.position);

        float positionSpawnar = alturaMapTerrain - boundsEnemy.min.y;
        
        enemy.position += Vector3.up * positionSpawnar;
    }
}
