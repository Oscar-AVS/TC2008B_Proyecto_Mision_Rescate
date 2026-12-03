using TMPro;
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
    public SimulationClient simulationClient;

    // textos de los resultados de victoria y derrota
    public TextMeshProUGUI winRescuedText;
    public TextMeshProUGUI winLostText;
    public TextMeshProUGUI winDamageText;
    public TextMeshProUGUI winTimeText;
    public TextMeshProUGUI loseRescuedText;
    public TextMeshProUGUI loseLostText;
    public TextMeshProUGUI loseDamageText;
    public TextMeshProUGUI loseTimeText;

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
        simulationClient.StartMission("random");
    }

    // inicia la misión en modo de búsqueda de rutas
    public void SelectDijkstraAndAStarSimulation()
    {
        SelectedMode = SimulationMode.DijkstraAndAStar;
        simulationClient.StartMission("intelligent");
    }

    // vuelve al turno inicial de la modalidad actual
    public void RestartMission()
    {
        if (SelectedMode == SimulationMode.None) return;

        simulationClient.RestartMission(SelectedMode == SimulationMode.Random ? "random" : "intelligent");
    }

    // muestra el tablero al recibir el estado inicial de flask
    public void ShowMission()
    {
        simulationControls.RestartSimulation();
        ShowPanel(null);
    }

    // congela la misión y muestra la victoria
    public void ShowWinPanel()
    {
        simulationControls.StopSimulation();
        CopyResults(winRescuedText, winLostText, winDamageText, winTimeText);
        ShowPanel(winPanel);
    }

    // congela la misión y muestra la derrota
    public void ShowLosePanel()
    {
        simulationControls.StopSimulation();
        CopyResults(loseRescuedText, loseLostText, loseDamageText, loseTimeText);
        ShowPanel(losePanel);
    }

    // copia los valores que ya muestra el tablero
    private void CopyResults(TextMeshProUGUI rescued, TextMeshProUGUI lost,
        TextMeshProUGUI damage, TextMeshProUGUI elapsed)
    {
        ControlBoard board = simulationControls.controlBoard;
        rescued.text = board.rescuedText.text;
        lost.text = board.lostText.text;
        damage.text = board.damageText.text;
        elapsed.text = timeManager.timerText.text;
    }

    // vuelve al menú y limpia la misión anterior
    public void ReturnToMainMenu()
    {
        simulationClient.ReturnToMenu();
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
