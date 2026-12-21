using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
public class PauseMenuBehaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    bool isPauseMenuActive = false;
    public GameObject pauseMenu;

    // Update is called once per frame
    void Update()
    {
        
       HandleKeyboardInput();
    }


    private void HandleKeyboardInput()
    {
         // escape for testing
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
    
            if (!isPauseMenuActive)
            {
                Debug.Log("Escape was pressed!");
                Pause();
            }
            else 
            {
                Debug.Log("Escape was pressed again!");
                Resume();

            }
        }
    }

    public void Pause()
    {
        pauseMenu.SetActive(true);
        isPauseMenuActive = true;
        Time.timeScale = 0; // makes the game stop in the background

    }

    public void Settings()
    {
        // should contain also audio
        pauseMenu.SetActive(false);
        isPauseMenuActive = false; // pause menu
        // setActive true for settings menu in the future
        Time.timeScale = 1; // turn to 0 in the future when settings menu is active
    }
    
    public void Restart()
    {
        Time.timeScale = 1; //restoring time before load 
        // so the game is ready to run before the new scene initializes.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    }

    public void Resume()
    {
        pauseMenu.SetActive(false);
        isPauseMenuActive = false;
        Time.timeScale = 1;

    }

    public void Exit() // havent decided yet if exit the game or return to main menu
    {
        // if return to main menu
        // SceneManager.LoadScene("Main Menu");
        // for now exit the pause menu 
        pauseMenu.SetActive(false);
        isPauseMenuActive = false;
        Time.timeScale = 1;
        
    }




}
