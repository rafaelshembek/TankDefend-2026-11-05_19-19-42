using UnityEngine;

public class CamFollower : MonoBehaviour
{
    [Header("GameObject Camera")]
    [SerializeField] Transform Cam;
    [Header("Configurações")]
    [SerializeField] Vector3 offset;
    [SerializeField ] private float velocidadeMovimentoCam = 5f;

    void Awake()
    {
        offset = new Vector3(0f,38f,19f);
    }

    // Update is called once per frame
    void Update()
    {

        Vector3 direcao = Cam.position + offset;
        transform.position = Vector3.Slerp(transform.position, direcao, velocidadeMovimentoCam * Time.deltaTime);

        transform.LookAt(Cam);
    }
}
