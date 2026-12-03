using UnityEngine;

[CreateAssetMenu(fileName = "TanqueEnemy", menuName = "Enemy/Tanque")]
public class EnemyDate : ScriptableObject
{
    [SerializeField] private string tipo;
    [SerializeField] private float speed;
    [SerializeField] private float speedRotation;
    [SerializeField] private float speeRotationTorret;
    [SerializeField] private int life;
    [SerializeField] private int nivel;
    [SerializeField] private float anguloVisao;
    [SerializeField] private float distanciaDeVisao;
    [SerializeField] private Transform prefabsTaque;
    [SerializeField] private float distanciaDeAtack;


    public Transform getPrefabs => prefabsTaque;
    public float Speed => speed;
    public float SpeedRotation => speedRotation;
    public float SpeedTorre => speeRotationTorret;
    public float Angulo => anguloVisao;
    public float DistanciaDeVisao => distanciaDeVisao;
    public float DistanciaAtack => distanciaDeAtack;
}
