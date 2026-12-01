using UnityEngine;
using UnityEngine.InputSystem;

public class WaveManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemySpawner enemySpawner;

    [Header("Wave Settings")]
    [SerializeField] private int currentWave = 1;
    [SerializeField] private int enemiesPerWave = 5;


    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StartWave();
        }
    }


    public void StartWave()
    {
        Debug.Log("Iniciando onde: " + currentWave);

        for (int i = 0; i < enemiesPerWave; i++)
        {
            enemySpawner.SpawnEnemy();
        }
    }
}
