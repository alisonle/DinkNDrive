using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene"); 
    }

   
        public void GoToMainMenu()
        {
            Time.timeScale = 1f; // reset in case game was paused
            SceneManager.LoadScene("MainMenu");
        }


    public void QuitGame()
    {
        Application.Quit();
 #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
 #endif
    }
}