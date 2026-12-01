using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SimulationControlUI : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private TextMeshProUGUI pauseButtonText;

    private bool isPaused = false;
    private bool isStopped = false;

    private void Start()
    {
        Time.timeScale = 1f;
        UpdatePauseLabel();
    }

    public void TogglePause()
    {
        if (isStopped) return;

        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        UpdatePauseLabel();
    }

    public void StopSimulation()
    {
        isStopped = true;
        isPaused = false;
        Time.timeScale = 0f;

        if (pauseButtonText != null)
        {
            pauseButtonText.text = "Pause";
        }
    }

    public void RestartSimulation()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void UpdatePauseLabel()
    {
        if (pauseButtonText != null)
        {
            pauseButtonText.text = isPaused ? "Resume" : "Pause";
        }
    }
}
