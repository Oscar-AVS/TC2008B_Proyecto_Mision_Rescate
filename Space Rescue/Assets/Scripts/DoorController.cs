using UnityEngine;

public class DoorController : MonoBehaviour
{
    // número de la compuerta en el tablero
    [Range(1, 12)] public int doorId;

    // marco y barrera de la compuerta cerrada
    public GameObject closedFrame;
    public GameObject closedBarrier;
    public GameObject openDoorPrefab;

    private GameObject openDoor;
    private bool initiallyOpen;
    private bool isOpen;

    // guarda el estado con el que empieza la escena
    private void Awake()
    {
        initiallyOpen = !closedBarrier.activeSelf;
        if (initiallyOpen) Open();
    }

    // muestra la variante abierta y desactiva la barrera
    public void Open()
    {
        if (isOpen) return;

        // reutiliza la misma variante cada vez que se abre
        if (openDoor == null)
        {
            openDoor = Instantiate(openDoorPrefab, transform, false);
            openDoor.transform.localPosition = Vector3.zero;
            openDoor.transform.localRotation = Quaternion.identity;
            openDoor.transform.localScale = Vector3.one;
        }

        closedBarrier.SetActive(false);
        closedFrame.SetActive(false);
        openDoor.SetActive(true);
        isOpen = true;
    }

    // restaura el marco y la barrera de la compuerta cerrada
    public void Close()
    {
        if (!isOpen) return;

        openDoor.SetActive(false);
        closedFrame.SetActive(true);
        closedBarrier.SetActive(true);
        isOpen = false;
    }

    // indica si el paso está abierto
    public bool IsOpen()
    {
        return isOpen;
    }

    // vuelve al estado inicial de la compuerta
    public void ResetDoor()
    {
        if (initiallyOpen) Open();
        else Close();
    }
}
