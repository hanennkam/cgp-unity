using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject keycardUI;
    public GameObject medkitUI;
    public GameObject accessDeniedUI;
    public GameObject levelCompleteUI;
    public GameObject gameOverUI;

    [Header("Display Durations")]
    public float keycardDisplayDuration = 3f;
    public float medkitDisplayDuration = 2f;
    public float accessDeniedDisplayDuration = 1f;

    private bool isGamePaused = false;

    void Start()
    {
        // Ensure all overlay panels start inactive
        if (keycardUI != null) keycardUI.SetActive(false);
        if (medkitUI != null) medkitUI.SetActive(false);
        if (accessDeniedUI != null) accessDeniedUI.SetActive(false);
        if (levelCompleteUI != null) levelCompleteUI.SetActive(false);
        if (gameOverUI != null) gameOverUI.SetActive(false);
    }

    public void ShowKeycardUI()
    {
        if (keycardUI != null)
        {
            StartCoroutine(ShowPanelTemporarily(keycardUI, keycardDisplayDuration));
        }
    }

    public void ShowMedkitUI()
    {
        if (medkitUI != null)
        {
            StartCoroutine(ShowPanelTemporarily(medkitUI, medkitDisplayDuration));
        }
    }

    public void ShowAccessDenied()
    {
        if (accessDeniedUI != null)
        {
            StartCoroutine(ShowPanelTemporarily(accessDeniedUI, accessDeniedDisplayDuration));
        }
    }

    public void ShowLevelComplete()
    {
        if (levelCompleteUI != null && !isGamePaused)
        {
            levelCompleteUI.SetActive(true);
            PauseGame();
        }
    }

    public void ShowGameOver()
    {
        if (gameOverUI != null && !isGamePaused)
        {
            gameOverUI.SetActive(true);
            PauseGame();
        }
    }

    void PauseGame()
    {
        isGamePaused = true;
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        isGamePaused = false;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    System.Collections.IEnumerator ShowPanelTemporarily(GameObject panel, float duration)
    {
        panel.SetActive(true);
        yield return new WaitForSeconds(duration);
        panel.SetActive(false);
    }
}