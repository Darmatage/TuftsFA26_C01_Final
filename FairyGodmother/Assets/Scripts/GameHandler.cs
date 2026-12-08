using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Collections;

public class GameHandler : MonoBehaviour
{
    private GameObject player;
    public GameInventory inventory; 
    private bool isPaused = false;
    public GameObject pauseMenu;

    //STATIC STUFF TO KEEP TRACK OF PROGRESS
    public const int LevelCount = 3;


    public static bool[] orderReceived = new bool[LevelCount];
    public static bool[] platformerCompleted = new bool[LevelCount];
    public static string lastLevelScene;

    public static void LoadLoseScene()
    {
        lastLevelScene = SceneManager.GetActiveScene().name;
        Time.timeScale = 1f;
        SceneManager.LoadScene("LoseScene"); // must match your lose scene's exact name
    }
    public static void ResetProgress()
    {
        orderReceived = new bool[LevelCount];
        platformerCompleted = new bool[LevelCount];
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
            // if (player != null) {

            //     pauseMenu.SetActive(false);
            // }
        if (pauseMenu != null)
            pauseMenu.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        //manage pause
        if (pauseMenu != null && Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused) {
                ResumeGame();
            } else {
                PauseGame();
            }
        }

        //manage inventory
        if (inventory != null)
        {
            if (Input.GetKeyDown(KeyCode.I))
                inventory.OpenCloseInventory();

            // if (Input.GetKeyDown(KeyCode.K))
            // {
            //     inventory.InventoryAdd("apple");
            //     Debug.Log("apple added");
            // } else if (Input.GetKeyDown(KeyCode.O)){
            //     inventory.InventoryAdd("wood");
            //     Debug.Log("wood added");
            // }
        }
    }


    public void StartGame() {
        ResetProgress();
        UnityEngine.SceneManagement.SceneManager.LoadScene("PotionRoom1");
    }

    public void MainMenu() {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame() {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    public void Credits() {
        SceneManager.LoadScene("Credits");
    }

    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        //time needs to be set to 1 before setting pauseMenu Active
        Time.timeScale = 1f;
        isPaused = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        pauseMenu.SetActive(false);
    }

    public void WinGame()
    {
        SceneManager.LoadScene("WinScene");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        isPaused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        //SceneManager.LoadScene("PotionRoom3");
    }

    public void RetryLastLevel()
    {
        Time.timeScale = 1f;
        isPaused = false;

        if (!string.IsNullOrEmpty(lastLevelScene))
            SceneManager.LoadScene(lastLevelScene);
        else
            SceneManager.LoadScene("PotionRoom1"); // fallback
    }
}
