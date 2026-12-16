using UnityEngine;

public class MovimientoCamara : MonoBehaviour
{
    public MovimientoJugador jugador;

    public float xMaxCam; // 4.69f
    public float xMinCam; // -1.21f
    public float yMaxCam; // 5.17f
    public float yMinCam; // -0.04f

    public float zCamara = -10;
    
    void Update()
    {

        // transform.position = jugador.transform.position;
        Vector3 destino = new Vector3 (jugador.transform.position.x, jugador.transform.position.y, zCamara);
        Vector3 origen = transform.position;
    
        if (destino.x < xMinCam) {
            destino.x = xMinCam;
        }

         if (destino.x > xMaxCam) {
            destino.x = xMaxCam;
        }

         if (destino.y < yMinCam) {
            destino.y = yMinCam;
        }

         if (destino.y > yMaxCam) {
            destino.y = yMaxCam;
        }


        //Recorrer solo un 10% de la ditancia enre la posicion inicial y el destino
        transform.position = Vector3.Lerp(origen, destino, 0.1f);
    }
}
