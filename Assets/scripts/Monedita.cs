using UnityEngine;
using System.Collections;
using TMPro;


public class Monedita : MonoBehaviour
{
    public TextMeshProUGUI texto;

    public ParticleSystem particles;
    public SpriteRenderer sprite;
    public Collider2D collider;

    void Start(){
        particles.Stop();
    }

    void CogerMoneda () {
        particles.Play();
        sprite.enabled = false;
        collider.enabled = false;
        //Debug.Log("TOCADO"); 
    
        // ejecutarun metodo dentro d 1 seg
        Invoke("ActualizarTexto", 1);
    // Tmbn se puede hacer un cautina. La sintaxis es laga y rara, pero tne ventjas
        StartCoroutine("ActualizarTextoCoroutine");
        // Desactivar un objeto 
        //gameObject.SetActive(false);

        // Destruir un objeto depues de un tiempo(en segundos)
        Destroy(gameObject, 3); // Dentro d 3 segundo se destruye

    }

    void OnTriggerEnter2D(Collider2D other) {
        
       // if (other.gameObject.tag == "Player") {
       if (other.CompareTag("Player")) {
            CogerMoneda();
        } else {
            Debug.Log("Moneda toca algo que no es player");
        }
   
        // Particulas, sonidos..

         // Cuando ganamos la monda:
         //texto.text = "1";
    }
    void ActualizarTexto() {
        texto.text = "1";
    }

    // La corutina. Necesita el using System.Collections
    IEnumerator ActualizarTextoCoroutine() {
        // Eperar 1 segundo y medio
        yield return new WaitForSeconds(1.5f);
        texto.text = "1";
    }

    void OnTriggerExit2D(Collider2D other) {
    }

     void OnTriggerStay2D(Collider2D other) {
    }



}

