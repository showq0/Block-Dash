using UnityEngine;
public class on_collision : MonoBehaviour
{
    public player_movment movment; 
    public GameManager gameManager; 
    void OnCollisionEnter(Collision collisionInfo)
    {
        // Debug.Log(collisionInfo.collider.name);
        if (collisionInfo.collider.tag == "constant cube")
        {
            // Debug.Log("we hit constant cube"); 
            movment.enabled = false;
            gameManager.EndGame();
        }

    }
    private void OnMouseUp()
    {
        Debug.Log("The Cube Button p");
    }
}
