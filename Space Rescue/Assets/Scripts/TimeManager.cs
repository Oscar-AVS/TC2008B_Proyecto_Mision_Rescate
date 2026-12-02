using TMPro;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    // texto del cronómetro en el tablero de control
    [SerializeField] private TextMeshProUGUI timerText;

    private float elapsedTime;
    private int displayedSeconds;
    // indica si se está mostrando una misión
    private bool isRunning;

    // prepara el cronómetro antes de mostrar el menú
    private void Awake()
    {
        ResetTimer();
    }

    // acumula tiempo de juego y refresca el texto cada segundo
    private void Update()
    {
        if (!isRunning) return;

        // el tiempo transcurrido por cuadro es cero en pausa o detención
        elapsedTime += Time.deltaTime;
        int totalSeconds = Mathf.FloorToInt(elapsedTime);
        if (totalSeconds == displayedSeconds) return;

        displayedSeconds = totalSeconds;
        timerText.text = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    // empieza o detiene el conteo sin borrar el tiempo
    public void SetRunning(bool running)
    {
        isRunning = running;
    }

    // devuelve el contador a cero
    public void ResetTimer()
    {
        elapsedTime = 0f;
        displayedSeconds = 0;
        timerText.text = "00:00";
    }
}
