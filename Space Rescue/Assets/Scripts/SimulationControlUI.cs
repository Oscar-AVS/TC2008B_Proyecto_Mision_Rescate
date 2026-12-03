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

    // paredes que recuperan su estado al reiniciar
    public WallController[] walls;

    // puntos de interés que se retiran al reiniciar
    public PDIController pdiController;

    // peligros y efectos que se eliminan al reiniciar
    public HazardController hazardController;

    // indica si la misión está en pausa
    private bool isPaused = false;
    // indica si hace falta reiniciar para continuar
    private bool isStopped = false;

    // busca un astronauta por el número de su indicador
    public AstronautController GetAstronaut(int id)
    {
        foreach (AstronautController astronaut in astronauts)
            if (astronaut.AstronautId == id) return astronaut;

        return null;
    }

    // busca la pared que ocupa el borde entre las casillas
    public WallController GetWall(int rowA, int columnA, int rowB, int columnB)
    {
        if (!BoardCoordinates.TryGetEdgeCenter(rowA, columnA, rowB, columnB, out Vector3 center))
            return null;

        foreach (WallController wall in walls)
            if (MatchesEdge(wall.transform.position, center)) return wall;

        return null;
    }

    // busca la compuerta que ocupa el borde entre las casillas
    public DoorController GetDoor(int rowA, int columnA, int rowB, int columnB)
    {
        if (!BoardCoordinates.TryGetEdgeCenter(rowA, columnA, rowB, columnB, out Vector3 center))
            return null;

        foreach (DoorController door in doors)
            if (MatchesEdge(door.transform.position, center)) return door;

        return null;
    }

    // traduce el estado de python al elemento que ocupa el borde
    public void ApplyEdgeState(int rowA, int columnA, int rowB, int columnB, int state)
    {
        switch (state)
        {
            case 0:
                // si el borde está libre, no hay una pared que sustituir
                GetWall(rowA, columnA, rowB, columnB)?.SetState(2);
                break;
            case 1:
                GetWall(rowA, columnA, rowB, columnB)?.SetState(0);
                break;
            case 2:
                GetDoor(rowA, columnA, rowB, columnB)?.Close();
                break;
            case 3:
                GetDoor(rowA, columnA, rowB, columnB)?.Open();
                break;
            case 4:
                GetWall(rowA, columnA, rowB, columnB)?.SetState(1);
                break;
        }
    }

    // admite pequeños ajustes visuales en las uniones
    private bool MatchesEdge(Vector3 position, Vector3 center)
    {
        const float tolerance = 0.25f;
        return Mathf.Abs(position.x - center.x) <= tolerance &&
            Mathf.Abs(position.z - center.z) <= tolerance;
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

        UpdatePauseLabel();
    }

    // restablece los controles y los elementos de la misión
    public void RestartSimulation()
    {
        ResetControls();
        timeManager.ResetTimer();
        controlBoard.ResetBoard();
        foreach (AstronautController astronaut in astronauts)
            astronaut.ResetAstronaut();
        foreach (DoorController door in doors)
            door.ResetDoor();
        foreach (WallController wall in walls)
            wall.ResetWall();
        pdiController.ClearPDIs();
        hazardController.ClearHazards();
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
