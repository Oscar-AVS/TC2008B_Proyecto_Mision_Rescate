using UnityEngine;

public class MenuManager : MonoBehaviour
{
    // modalidades disponibles antes y durante la misión
    public enum SimulationMode
    {
        None,
        Random,
        DijkstraAndAStar
    }

    // pantallas del menú y de resultados
    public GameObject startPanel;
    public GameObject winPanel;
    public GameObject losePanel;
    // interfaz que se muestra durante la misión
    public GameObject missionPanel;
    public GameObject simulationButtons;
    // referencia para restablecer la pausa y la detención
    public SimulationControlUI simulationControls;
    public TimeManager timeManager;

    // guarda la modalidad elegida durante la misión
    public SimulationMode SelectedMode { get; private set; }

    // abre el menú al iniciar la escena
    private void Start()
    {
        ReturnToMainMenu();
    }

    // inicia la misión en modo aleatorio
    public void SelectRandomSimulation()
    {
        SelectedMode = SimulationMode.Random;
        RestartMission();
    }

    // inicia la misión en modo de búsqueda de rutas
    public void SelectDijkstraAndAStarSimulation()
    {
        SelectedMode = SimulationMode.DijkstraAndAStar;
        RestartMission();
    }

    // restablece los controles y vuelve al tablero con la misma modalidad
    public void RestartMission()
    {
        simulationControls.RestartSimulation();
        ShowPanel(null);
    }

    // congela la misión y muestra la victoria
    public void ShowWinPanel()
    {
        simulationControls.StopSimulation();
        ShowPanel(winPanel);
    }

    // congela la misión y muestra la derrota
    public void ShowLosePanel()
    {
        simulationControls.StopSimulation();
        ShowPanel(losePanel);
    }

    // vuelve al menú y limpia la misión anterior
    public void ReturnToMainMenu()
    {
        SelectedMode = SimulationMode.None;
        ShowPanel(startPanel);
        simulationControls.RestartSimulation();
    }

    // muestra la pantalla indicada u oculta todas para jugar
    private void ShowPanel(GameObject panel)
    {
        timeManager.SetRunning(panel == null && SelectedMode != SimulationMode.None);
        startPanel.SetActive(panel == startPanel);
        winPanel.SetActive(panel == winPanel);
        losePanel.SetActive(panel == losePanel);

        // deja visible la interfaz de la misión solo al jugar
        missionPanel.SetActive(panel == null);
        simulationButtons.SetActive(panel == null);
    }
}
