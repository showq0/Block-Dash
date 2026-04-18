
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
public class GameManager : MonoBehaviour
{
    // bool GameHasEnded = false; 
    public float restartDelay = 500f ; 
    public TextMeshProUGUI scoretext ;
    public void EndGame()
    {
    
        Debug.Log("game over"); 
        scoretext.text = "GAMEOVER";          
        Invoke("RestartGame", restartDelay);
    }
    void RestartGame()
    {
        // SceneManager.LoadScene("SampleScene");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
    }
}
