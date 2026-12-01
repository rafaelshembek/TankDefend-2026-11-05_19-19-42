using UnityEngine;

[CreateAssetMenu(fileName = "TanqueEnemy", menuName = "Enemy/Tanque")]
public class EnemyDate : ScriptableObject
{
    [SerializeField] private string tipo;
    [SerializeField] private float speed;
    [SerializeField] private float speedRotation;
    [SerializeField] private int life;
    [SerializeField] private int nivel;
    [SerializeField] private Transform prefabsTaque;


    public Transform getPrefabs => prefabsTaque;
    public float Speed => speed;
    public float SpeedRotation => speedRotation;
}
