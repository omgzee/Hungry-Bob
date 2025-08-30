using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
    
{
    public int playerScore;
    public Text scoreText;
    public GameObject GameOverScreen;
    public AudioSource clickSound;
    

    public void addScore(int scoreToAdd)
    {
        playerScore = playerScore + scoreToAdd;
        scoreText.text = playerScore.ToString();
        
    }

    public void RestartGame()
    {
        clickSound.Play();
        Invoke("ReloadScene", 0.1f); 
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


    public void gameOver()
    {
        GameOverScreen.SetActive(true);
    }
  
}
