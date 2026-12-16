using UnityEngine;

public class MovingPlatfom : MonoBehaviour

{
    public float xMaxPosicion;
    public float xMinPosicion;
    public float yMaxPosicion;
    public float yMinPosicion;
    public float speed;
    
    int direction;

    void Update()
    {
            // Paracomprobar imos llegdo y en ese caso cambiar la direccion
        DecidirDireccion();
        Move();
        
        

    }

    

    void Move() {
        
       if (transform.position.x <= xMinPosicion) {
              direction = +1;
        }

        if (transform.position.x >= xMaxPosicion) {
            direction = -1;
        }

        transform.position += new Vector3(direction * speed * Time.deltaTime, 0,0);


    
    }

    void DecidirDireccion() {

    }
}
