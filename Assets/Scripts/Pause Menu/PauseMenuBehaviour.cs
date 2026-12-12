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
        

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Debug.Log("Escape was pressed!");
        }

        if (!isMenuActive && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            pauseMenu.SetActive(true);
            isMenuActive = true;
        }

        else if (isMenuActive && Keyboard.current.escapeKey.wasPressedThisFrame) 
        {
            pauseMenu.SetActive(false);
            isMenuActive = false;
        }
    }

    public void Pause()
    {
        pauseMenu.SetActive(true);

    }

    public void Settings()
    {
        // should contain also audio
    }
    
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Resume()
    {
        pauseMenu.SetActive(false);
    }

    public void Exit() // havent decided yet if exit the game or return to main menu
    {
        // if return to main menu
        // SceneManager.LoadScene("Main Menu");
    }




}
