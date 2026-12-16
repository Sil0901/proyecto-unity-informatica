using UnityEngine;

public class DataPersistente : MonoBehaviour
{
    // la palabra static significa q un atributo
    // igual para das las copias de esta clase
    // Si lo modificamos desde un script cualquiera,
    // se modifica para tdos los scripts

    public static int numMonedas;
    public static bool haGanado;
}
