using UnityEngine;

public class AstronautController : MonoBehaviour
{
    // número del astronauta y velocidad en unidades por segundo
    [Range(1, 6)] public int astronautId;
    [Min(0.01f)] public float moveSpeed = 5f;

    // luz del casco y sus dos materiales
    public Renderer carryIndicator;
    public Material ledOff;
    public Material ledOn;
    public ControlBoard controlBoard;

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Vector3 destination;

    public int AstronautId => astronautId;

    // guarda la ubicación y la orientación para el reinicio
    private void Awake()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        destination = initialPosition;
    }

    // avanza hacia el destino sin moverse ni girar durante una pausa
    private void Update()
    {
        float step = moveSpeed * Time.deltaTime;
        if (step <= 0f || transform.position == destination) return;

        Vector3 direction = destination - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.000001f)
            transform.rotation = Quaternion.LookRotation(direction);

        transform.position = Vector3.MoveTowards(transform.position, destination, step);
    }

    // recibe un destino en coordenadas del mundo
    public void SetDestination(Vector3 position)
    {
        destination = position;
    }

    // recibe una casilla y conserva la altura inicial del astronauta
    public bool SetDestination(int row, int column)
    {
        if (!BoardCoordinates.IsValid(row, column)) return false;

        Vector3 position = BoardCoordinates.GetWorldPosition(row, column);
        position.y = initialPosition.y;
        SetDestination(position);
        return true;
    }

    // indica si el astronauta todavía está en camino
    public bool IsMoving()
    {
        return transform.position != destination;
    }

    // coloca al astronauta directamente en la casilla indicada
    public void PlaceAtCell(int row, int column)
    {
        if (SetDestination(row, column))
            transform.position = destination;
    }

    // refleja la carga en el casco y en el tablero de control
    public void SetCarryingAlien(bool isCarrying)
    {
        carryIndicator.sharedMaterial = isCarrying ? ledOn : ledOff;
        controlBoard.SetAstronautIndicator(astronautId, isCarrying);
    }

    // vuelve al punto inicial, cancela el movimiento y apaga la luz
    public void ResetAstronaut()
    {
        transform.SetPositionAndRotation(initialPosition, initialRotation);
        destination = initialPosition;
        SetCarryingAlien(false);
    }
}
