using UnityEngine;

public class MovYPlat : MonoBehaviour
{
    public float Yinicial;
    public float Amplitud;
    public float frecuencia;
    public float PosX;
    public float PosZ;

    void Update()
    {
       transform.position = new Vector3 ( PosX, Yinicial + Amplitud * Mathf.Cos(frecuencia * Time.time), PosZ );
    }
}

// tranformposition