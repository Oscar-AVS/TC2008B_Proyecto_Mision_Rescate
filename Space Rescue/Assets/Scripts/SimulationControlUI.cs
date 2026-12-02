using UnityEngine;
using TMPro;

public class SimulationControlUI : MonoBehaviour
{
    [Header("Referencias UI")]
    // etiqueta que alterna entre pausar y reanudar
    public TextMeshProUGUI pauseButtonText;

    // cronómetro que se reinicia junto con los controles
    public TimeManager timeManager;

    // tablero que se limpia al reiniciar la misión
    public ControlBoard controlBoard;

    // astronautas que vuelven a su posición inicial al reiniciar
    public AstronautController[] astronauts;

    // compuertas que recuperan su estado al reiniciar
    public DoorController[] doors;

    // indica si la misión está en pausa
    private bool isPaused = false;
    // indica si hace falta reiniciar para continuar
    private bool isStopped = false;

    // activa el avance del tiempo y actualiza el botón al iniciar
    private void Start()
    {
        Time.timeScale = 1f;
        UpdatePauseLabel();
    }

    // alterna entre pausar y reanudar
    public void TogglePause()
    {
        // solo se puede reanudar una misión que no se haya detenido
        if (isStopped) return;

        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        UpdatePauseLabel();
    }

    // detiene la misión y devuelve al botón su texto inicial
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

    // reinicia los controles, el tablero, los astronautas y las compuertas
    public void RestartSimulation()
    {
        ResetControls();
        timeManager.ResetTimer();
        controlBoard.ResetBoard();
        foreach (AstronautController astronaut in astronauts)
            astronaut.ResetAstronaut();
        foreach (DoorController door in doors)
            door.ResetDoor();
    }

    // restablece el avance del tiempo y el botón de pausa
    public void ResetControls()
    {
        isPaused = false;
        isStopped = false;
        Time.timeScale = 1f;
        UpdatePauseLabel();
    }

    // muestra la acción disponible según el estado de pausa
    private void UpdatePauseLabel()
    {
        if (pauseButtonText != null)
        {
            pauseButtonText.text = isPaused ? "Resume" : "Pause";
        }
    }
}
