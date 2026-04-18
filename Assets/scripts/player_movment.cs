using UnityEngine;

public class player_movment : MonoBehaviour
{

    public Rigidbody rb; 
    public float forwardForce = 500f; 
    // Start is called before the first frame update
    void Start()
    {
        // Debug.Log("hello World");
        // rb.useGravity = false ;
        // Debug.Log(Time.deltaTime);
        rb.AddForce(0, 2, 5);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // Debug.Log(Time.deltaTime);
        rb.AddForce(0, 0, forwardForce *Time.deltaTime); 
        // rb.AddForce(0, 0, forwardForce *Time.deltaTime); //add fouce to the z axis 
        // if (Input.GetKey("up"))
        // {
        //     rb.AddForce(0, 0, forwardForce *Time.deltaTime); 
        // }
        // if (Input.GetKey("down"))
        // {
        //     rb.AddForce(0, 0, -forwardForce *Time.deltaTime); 
        // }
        if (Input.GetKey("left"))
        {
            rb.AddForce(-forwardForce *Time.deltaTime, 0, 0); 
        }
        if (Input.GetKey("right"))
        {
            rb.AddForce(forwardForce *Time.deltaTime, 0, 0); 
        }
        if (rb.position.y< -1f)
        {
            FindObjectOfType<GameManager>().EndGame();
        }
    }
}
