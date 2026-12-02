using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ControlBoard : MonoBehaviour
{
    // textos de los contadores del tablero
    public TextMeshProUGUI rescuedText;
    public TextMeshProUGUI lostText;
    public TextMeshProUGUI damageText;

    // zonas que muestran los extraterrestres de cada contador
    public VictimZonesController victimZones;

    // indicadores en orden, del astronauta uno al seis
    public Image[] astronautIndicators;
    private Color[] indicatorColors;

    // guarda los colores originales y limpia el tablero al iniciar
    private void Awake()
    {
        indicatorColors = new Color[astronautIndicators.Length];
        for (int i = 0; i < astronautIndicators.Length; i++)
            indicatorColors[i] = astronautIndicators[i].color;

        ResetBoard();
    }

    // muestra cuántos extraterrestres se han rescatado
    public void UpdateRescued(int count)
    {
        rescuedText.text = $"{count}/7";
        victimZones.UpdateRescued(count);
    }

    // muestra cuántos extraterrestres se han perdido
    public void UpdateLost(int count)
    {
        lostText.text = $"{count}/4";
        victimZones.UpdateLost(count);
    }

    // muestra el daño acumulado de la estación
    public void UpdateDamage(int count)
    {
        damageText.text = $"{count}/24";
    }

    // enciende o atenúa el indicador del astronauta indicado
    public void SetAstronautIndicator(int astronautNumber, bool isOn)
    {
        int index = astronautNumber - 1;
        if (index < 0 || index >= astronautIndicators.Length) return;

        Color color = indicatorColors[index];
        if (!isOn) color.a *= 0.28f;
        astronautIndicators[index].color = color;
    }

    // devuelve los contadores a cero y apaga los indicadores
    public void ResetBoard()
    {
        UpdateRescued(0);
        UpdateLost(0);
        UpdateDamage(0);

        for (int i = 1; i <= astronautIndicators.Length; i++)
            SetAstronautIndicator(i, false);
    }
}
