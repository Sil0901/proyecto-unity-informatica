using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour

{
   
   public void StartGame(){
    Debug.Log("Start Game"); 

    // Cargar escena de juego
    SceneManager.LoadScene("SampleScene");
   }

   public void ExitGame() {
    Debug.Log("Exit Game");
    Application.Quit();
   }

}
