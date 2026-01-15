using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform objetivo; 
    public float suavizado = 0.125f; 
    public Vector3 desfase; 

    void LateUpdate()
    {
        if (objetivo != null)
        {
            Vector3 posicionDeseada = new Vector3(objetivo.position.x + desfase.x, Mathf.Max(0, objetivo.position.y + desfase.y), desfase.z);
            Vector3 posicionSuavizada = Vector3.Lerp(transform.position, posicionDeseada, suavizado);
            transform.position = posicionSuavizada;
        }
    }
}