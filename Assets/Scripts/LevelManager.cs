using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] string sceneName;
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] GameObject victoryPanel;

    private bool isPaused = false;

    private void Start()
    {
        gameOverPanel.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        PauseGame();
    }

    private void PauseGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPaused)
            {
                Cursor.visible = true;
                isPaused = true;
                pausePanel.SetActive(true);
                Time.timeScale = 0;

            }
            else
            {
                Cursor.visible = false;
                isPaused = false;
                pausePanel.SetActive(false);
                Time.timeScale = 1;
            }
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(sceneName);
    }

    public void StartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        if (Application.isEditor)
        {
            UnityEditor.EditorApplication.isPlaying = false;
        }
        else
        {
            Application.Quit();
        }
    }

    public void AccessMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MenuScene");
    }

    public void GameOver()
    {
        Cursor.visible = true;
        gameOverPanel.SetActive(true);
        Debug.Log("Game Over.");
        Debug.Log(gameOverPanel.name);
        Time.timeScale = 0;
    }

    public void Victory()
    {
        Cursor.visible = true;
        victoryPanel.SetActive(true);
        Time.timeScale = 0;
    }
}
