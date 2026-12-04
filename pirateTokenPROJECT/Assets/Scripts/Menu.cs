using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;


public class Menu : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject optionsMenu;
    public GameObject optionsButton;
    public GameObject backButton;
    public GameObject restartButton;
    public GameObject resumeButton;
    public UnityEngine.UI.Slider spawnSlider;
    public static int spawnAmount = 3;



    void Start()
    {
        spawnSlider.minValue = 3;
        spawnSlider.maxValue = 8;
        spawnSlider.wholeNumbers = false;

        pauseMenu.SetActive(false); //hide menu
        optionsMenu.SetActive(false); //hide options

        spawnSlider.onValueChanged.AddListener(SliderSetSpawnAmount);
        SliderSetSpawnAmount(5);

    }
    void SliderSetSpawnAmount(float value)
    {
        if (value < 4f)
        {
            spawnAmount = 3;
            spawnSlider.SetValueWithoutNotify(3);
        }
        else if (value < 6.5f)
        {
            spawnAmount = 5;
            spawnSlider.SetValueWithoutNotify(5);

        }
        else
        {
            spawnAmount = 9;
            spawnSlider.SetValueWithoutNotify(9);
        }

        Debug.Log(" Spawn Amount: " + spawnAmount);
    }
    public void Options()
    {
        pauseMenu.SetActive(false);
        optionsMenu.SetActive(true);


        Debug.Log("Options Menu");
    }

    public void BackButton()
    {
        optionsMenu.SetActive(false);
        pauseMenu.SetActive(true);

        Debug.Log("Back to Menu");
    }    
    public void PauseGame()
    {
        pauseMenu.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("Game Paused");
    }
    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        {
            Debug.Log("Play Game");
        }
    }


    public void ResumeGame()
    {
        pauseMenu.SetActive(false);

        Time.timeScale = 1f;
        
            Debug.Log("Game Resumed");

        
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Debug.Log("Game Restart");

    }

    public void StopGame()
    {

        Debug.Log("End Game");

#if UNITY_EDITOR

        UnityEditor.EditorApplication.isPlaying = false;
#else
        
        Application.Quit();

#endif


    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)

        // Toggle menu on or off
        // pauseMenu.SetActive(!pauseMenu.activeSelf);
        {
            if (optionsMenu.activeSelf)
            {
                BackButton(); 
            }
            else if (pauseMenu.activeSelf)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }
}
        
         

