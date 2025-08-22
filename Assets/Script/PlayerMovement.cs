using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]private float speed; 
    private Rigidbody2D body;
    private Animator anim;

    private void Awake() // Called when the script instance is being loaded
    {
        body = GetComponent<Rigidbody2D>(); // Get the Rigidbody2D component attached to this GameObject
        anim = GetComponent<Animator>(); // Get the Animation component attached to this GameObject
    }

    private void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal"); // Get horizontal input (A/D or Left/Right arrow keys)
        body.velocity = new Vector2(horizontalInput * speed, body.velocity.y); // Set the velocity based on input

        // Flip the player sprite based on movement direction
        if (horizontalInput > 0.01f)
            transform.localScale = Vector3.one; // Face right

        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1); // Face left


        if (Input.GetKey(KeyCode.Space))
        {
            body.velocity = new Vector2(body.velocity.x, speed);
        }

        // set animator parameter
        anim.SetBool("Run", horizontalInput != 0); // Set the "Run" parameter to true if there is horizontal input
    }
}
