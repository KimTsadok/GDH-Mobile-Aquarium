using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
public class PauseMenuBehaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    bool isMenuActive = false;
    public GameObject pauseMenu;

    // Update is called once per frame
    void Update()
    {
        
        // escape for testing
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Debug.Log("Escape was pressed!");
       

        if (!isMenuActive && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            pauseMenu.SetActive(true);
            isMenuActive = true;
            Time.timeScale = 0;
        }

        else if (isMenuActive && Keyboard.current.escapeKey.wasPressedThisFrame) 
        {
            pauseMenu.SetActive(false);
            isMenuActive = false;
            Time.timeScale = 1;

        }
        }
    }

    public void Pause()
    {
        pauseMenu.SetActive(true);
        isMenuActive = true;
        Time.timeScale = 0; // makes the game stop in the background

        /*if (isMenuActive)
        {
            pauseMenu.SetActive(false);
            Time.timeScale = 0;
            isMenuActive = false;

        }*/

    }

    public void Settings()
    {
        // should contain also audio
        Time.timeScale = 1;
    }
    
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;

    }

    public void Resume()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1;

    }

    public void Exit() // havent decided yet if exit the game or return to main menu
    {
        // if return to main menu
        // SceneManager.LoadScene("Main Menu");
        Time.timeScale = 1;
    }




}
