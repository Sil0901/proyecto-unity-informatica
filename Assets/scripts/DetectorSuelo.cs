using UnityEngine;

public class DetectorSuelo : MonoBehaviour
{
    public MovimientoJugador jugador;

    void OnTriggerEnter2D(Collider2D other) {
        // La variable "grounded" de MovimientoJugador sea true
        jugador.grounded = true;

    }

    void OnTriggerExit2D(Collider2D other) {
        // La variable "grounded" de MovimientoJugador sea false
        jugador.grounded = false;

    }

    void OnTriggerStay2D(Collider2D other) {
        // La variable "grounded" de MovimientoJugador sea true
        jugador.grounded = true;

    }
}
