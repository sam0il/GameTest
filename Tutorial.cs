using UnityEngine;
using UnityEngine.InputSystem;
//movement for the player
public class Tutorial : MonoBehaviour
{
    private float speed = 5f;
    private float rotationspeed = 15f;
    private Vector3 turn;
    void Start()
    {
        
    }


    void Update()
    {
        float Horizontal = Input.GetAxis("Horizontal");
        //IF we change from GetAxis to GetAxisRaw it will directly take -1 and 1 
        // like when the player moves to right it goes automaticly to -1 or 1 which is left and right 
        // (L) -1---------- 0 -------------1 (R)
        float Vertical = Input.GetAxis("Vertical");

        Vector3 movementDirection = new Vector3(Horizontal, 0f, Vertical); //(X,  Y , Z)
        transform.position += movementDirection * speed * Time.deltaTime;
        // movementDirection = movementDirection.normalized;
        // In this current code the player will still move a little bit even if the player stopped pressing the input buttons
        //This is because in the Input manager we have Gravity to be setted to some value if we change that to 0 the cube(player) will insta stop.
        movementDirection.Normalize(); // so the cube(player) will have the same speed on all the directions.

        if (movementDirection != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(forward: movementDirection, upwards: Vector3.up);
            // the easiest way to rotate the cube(player) based on our movements
            transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            toRotation,
            rotationspeed * Time.deltaTime
            );
        }
        Mouse();
    }
        void Mouse()
        {
            turn.x += Input.GetAxis("Mouse X");
            turn.y += Input.GetAxis("Mouse Y");
            transform.localRotation = Quaternion.Euler(turn.y * rotationspeed, turn.x * rotationspeed, 0);
        }
    
    
}
