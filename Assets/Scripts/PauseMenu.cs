using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    
   public static bool GameisPaused = false;
   public GameObject pauseMenuUI;
   public GameObject buttonPause;
   public GameObject settingsUI;


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameisPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void ButtonClickPause()
    {

        if (GameisPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }

    }

    

    public void Resume ()
    {
        pauseMenuUI.SetActive(false);
        buttonPause.SetActive(true);
        Time.timeScale = 1f;
        GameisPaused = false;
    }

    void Pause ()
    {
        pauseMenuUI.SetActive(true);
        buttonPause.SetActive(false);
        Time.timeScale = 0f;
        GameisPaused = true;
    }

    public void Menu ()
    {
        pauseMenuUI.SetActive(false);
        buttonPause.SetActive(false);
        settingsUI.SetActive(true);
        Time.timeScale = 0f;
        GameisPaused = true;
    }

    public void BackFromSettings()
    {
        settingsUI.SetActive(false);
        pauseMenuUI.SetActive(true);
        buttonPause.SetActive(false); 
        Time.timeScale = 0f;
        GameisPaused = true;
    }
}
