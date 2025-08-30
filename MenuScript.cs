using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    public AudioSource clickSound;
    public void PlayGame()
    {
        if (clickSound != null)
            clickSound.Play();

        Invoke("LoadGame", 0.1f);
    }
    private void LoadGame()
    {
        SceneManager.LoadSceneAsync(1);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
