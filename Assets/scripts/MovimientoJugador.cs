using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    public float velocidad;
    public float fuerzaSalto;

    // Referencia al rigid body
    public Rigidbody2D rb;

    public bool grounded;

    public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Start Llamado");
    }

    // Update is called once per frame
    void Update()
     {
       Move();
       Jump();
    
     } 
 


    void Move() {
       bool isWalking = false;
       int direction = +1; //+1, -1 segun donde mire

        // moverse a la derecha
       if (Input.GetKey("d")) { 
        isWalking = true;
        transform.position += new Vector3(velocidad * Time.deltaTime, 0,0);
       } 

       // moverse a la izquierda cuando pulsas la "a"
       if (Input.GetKey("a")) {
        direction = -1;
        isWalking = true;
        transform.position += new Vector3(-velocidad * Time.deltaTime, 0,0);
        } 

        transform.localScale = new Vector3(direction, 1, 1);
        animator.SetBool("isWalking", isWalking);

    }   

    void Jump() {
        // Salto usando fisicas del rigid body 
       if (Input.GetKeyDown(KeyCode.Space) && grounded) {
        rb.AddForce(transform.up * fuerzaSalto);
        }
    }

}
