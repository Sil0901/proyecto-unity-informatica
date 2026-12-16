using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class FinalScene : MonoBehaviour

{
   public TextMeshProUGUI texto;

   public void StartGame(){
    Debug.Log("Start Game");
    // Cargar escena de juego
    DataPersistente.numMonedas = 0;
    SceneManager.LoadScene("SampleScene");
   }

   public void ExitGame() {
    Debug.Log("Exit Game");
    Application.Quit();
   }



   void Start () {
      if (DataPersistente.haGanado == true) {
         texto.text =  "GORDITO!te has comido" + 6; 
      }
      else {
            texto.text = "TE HAS MUERTO DE HAMBRE";

         }

      
   }

}
