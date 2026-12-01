using UnityEngine;

public class TurretTilt : MonoBehaviour
{
    [SerializeField] private Transform body;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    void LateUpdate()
    {
        if (body == null) return;
        
        transform.rotation = body.rotation;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
