using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class SimulationClient : MonoBehaviour
{
    public string baseUrl = "http://127.0.0.1:5001";
    public MenuManager menu;

    private SimulationControlUI Controls => menu.simulationControls;
    private HazardController Hazards => Controls.hazardController;
    private PDIController Points => Controls.pdiController;

    private readonly Dictionary<int, Vector2Int> agentCells = new();
    private readonly Dictionary<Vector2Int, string> hazardTypes = new();
    private readonly HashSet<int> pointIds = new();

    private string serverMode;
    private string pendingMode;
    private string pendingRoute;
    private int revision;
    private bool running;
    private SimulationData response;
    private long responseCode;
    private CounterData displayedCounters;

    [Serializable]
    private class StartRequest
    {
        public string mode;
    }

    // una sola corrutina envía las peticiones y reproduce los turnos
    private void Start()
    {
        StartCoroutine(Run());
    }

    // pide una partida nueva en la modalidad elegida
    public void StartMission(string mode)
    {
        Queue("/start", mode);
    }

    // conserva la semilla cuando se reinicia la misma partida
    public void RestartMission(string mode)
    {
        Queue(serverMode == mode ? "/reset" : "/start", mode);
    }

    // deja de reproducir la misión y solicita el reinicio remoto
    public void ReturnToMenu()
    {
        if (revision != 0)
            Queue("/reset", null);
    }

    // reemplaza la orden pendiente sin interrumpir una petición en curso
    private void Queue(string route, string mode)
    {
        revision++;
        running = false;
        pendingRoute = route;
        pendingMode = mode;
        if (mode != null) Controls.StopSimulation();
    }

    // espera a que termine la ronda antes de pedir la siguiente
    private IEnumerator Run()
    {
        while (true)
        {
            int version = revision;
            if (pendingRoute != null)
            {
                string route = pendingRoute;
                string mode = pendingMode;
                pendingRoute = null;

                if (route == "/start")
                    yield return StartOnServer(mode);
                else if (serverMode != null)
                {
                    yield return Request("/reset", "");
                    // si flask perdió la partida, vuelve a crear la modalidad elegida
                    if (responseCode == 409)
                    {
                        serverMode = null;
                        if (version == revision && mode != null)
                            yield return StartOnServer(mode);
                    }
                }
                else
                    response = null;

                if (version == revision && mode != null && response != null)
                {
                    yield return Request("/estado");
                    if (version != revision || response == null) continue;

                    agentCells.Clear();
                    hazardTypes.Clear();
                    pointIds.Clear();
                    menu.ShowMission();
                    ApplySnapshot(response);
                    running = true;
                }
            }
            else if (running && Time.timeScale > 0f)
            {
                yield return Request("/paso", "");
                if (version != revision) continue;
                if (response == null)
                {
                    running = false;
                    Controls.StopSimulation();
                    continue;
                }

                SimulationData round = response;
                foreach (SimulationEventData item in round.events)
                {
                    yield return WaitForResume(version);
                    if (version != revision) break;
                    yield return ApplyEvent(item, version);
                }

                while (version == revision && (Time.timeScale == 0f || Hazards.HasActiveEffects))
                    yield return null;
                if (version != revision) continue;

                ApplySnapshot(round);
                if (round.status == "finished")
                {
                    running = false;
                    if (round.result == "win") menu.ShowWinPanel();
                    else if (round.result == "lose") menu.ShowLosePanel();
                    else Controls.StopSimulation();
                }
            }

            yield return null;
        }
    }

    // guarda la modalidad solo después de que flask confirma el inicio
    private IEnumerator StartOnServer(string mode)
    {
        serverMode = null;
        yield return Request("/start", JsonUtility.ToJson(new StartRequest { mode = mode }));
        if (response != null) serverMode = mode;
    }

    // espera sin bloquear mientras la partida está en pausa o detenida
    private IEnumerator WaitForResume(int version)
    {
        while (version == revision && Time.timeScale == 0f)
            yield return null;
    }

    // lee el estado de flask y detiene el ciclo si la respuesta falla
    private IEnumerator Request(string path, string body = null)
    {
        response = null;
        responseCode = 0;
        string url = baseUrl?.TrimEnd('/') + path;
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri address) ||
            (address.Scheme != Uri.UriSchemeHttp && address.Scheme != Uri.UriSchemeHttps))
        {
            Debug.LogWarning("la dirección de flask debe usar http o https", this);
            yield break;
        }

        using UnityWebRequest request = body == null
            ? UnityWebRequest.Get(url)
            : UnityWebRequest.Post(url, body, "application/json");
        request.timeout = 8;
        UnityWebRequestAsyncOperation operation;
        try
        {
            operation = request.SendWebRequest();
        }
        catch (InvalidOperationException error)
        {
            Debug.LogWarning($"flask {path}: {error.Message}", this);
            yield break;
        }

        yield return operation;
        responseCode = request.responseCode;

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning($"flask {path}: {request.error} {request.downloadHandler.text}", this);
            yield break;
        }

        try
        {
            response = JsonUtility.FromJson<SimulationData>(request.downloadHandler.text);
            if (response == null || response.agents == null || response.edges == null ||
                response.pointsOfInterest == null || response.hazards == null ||
                response.events == null || response.counters == null)
                throw new ArgumentException("respuesta de simulación incompleta");
        }
        catch (ArgumentException error)
        {
            response = null;
            Debug.LogWarning($"flask {path}: {error.Message}", this);
        }
    }

    // representa cada evento en el orden entregado por flask
    private IEnumerator ApplyEvent(SimulationEventData item, int version)
    {
        Vector2Int cell = new Vector2Int(item.row, item.col);
        switch (item.tipo)
        {
            case "move":
                yield return MoveAgent(item.id, cell, version);
                if (version == revision) RemoveHazard(cell, true);
                break;
            case "stunned":
                PlaceAgent(item.id, cell);
                Controls.GetAstronaut(item.id)?.SetCarryingAlien(false);
                break;
            case "open":
            case "close":
            case "hit":
                if (agentCells.TryGetValue(item.id, out Vector2Int origin))
                    Controls.ApplyEdgeState(origin.x, origin.y, cell.x, cell.y,
                        item.tipo == "open" ? 3 : item.tipo == "close" ? 2 : 0);
                break;
            case "clear":
                RemoveHazard(cell, true);
                break;
            case "victim":
            case "falseAlarm":
                int id = cell.x * BoardCoordinates.ColumnCount + cell.y + 1;
                if (item.tipo == "victim") Points.RevealVictim(id);
                else Points.RevealFalseAlarm(id);
                float revealTime = 0.35f;
                while (version == revision && revealTime > 0f)
                {
                    yield return null;
                    revealTime -= Time.deltaTime;
                }
                if (version != revision) yield break;
                if (item.tipo == "victim") Controls.GetAstronaut(item.id)?.SetCarryingAlien(true);
                RemovePoint(id);
                break;
            case "rescue":
                Controls.GetAstronaut(item.id)?.SetCarryingAlien(false);
                Controls.controlBoard.UpdateRescued(++displayedCounters.rescued);
                break;
            case "alien_lost":
                Controls.controlBoard.UpdateLost(displayedCounters.lost += item.count);
                break;
            case "meteorito_cae":
                PlaceHazard(cell, "meteorite");
                break;
            case "radiacion_aparece":
                PlaceHazard(cell, "radiation");
                RemovePoint(cell.x * BoardCoordinates.ColumnCount + cell.y + 1);
                break;
            case "explosion":
                foreach (ExplosionStepData step in item.pasos)
                    if (step.esPared)
                        Controls.ApplyEdgeState(step.c1[0], step.c1[1], step.c2[0], step.c2[1], step.estadoNuevo);

                Hazards.PlayRadiationExplosion(cell, FloorPosition(cell));
                break;
        }
    }

    // anima solo cruces adyacentes que ya estén abiertos en unity
    private IEnumerator MoveAgent(int id, Vector2Int target, int version)
    {
        AstronautController actor = Controls.GetAstronaut(id);
        if (actor == null || !BoardCoordinates.IsValid(target.x, target.y)) yield break;

        if (agentCells.TryGetValue(id, out Vector2Int origin) &&
            BoardCoordinates.TryGetEdgeCenter(origin.x, origin.y, target.x, target.y, out _) &&
            (Controls.GetWall(origin.x, origin.y, target.x, target.y)?.GetState() ?? 2) == 2 &&
            (Controls.GetDoor(origin.x, origin.y, target.x, target.y)?.IsOpen() ?? true))
        {
            actor.SetDestination(target.x, target.y);
            while (version == revision && (Time.timeScale == 0f || actor.IsMoving()))
                yield return null;
        }
        else
            actor.PlaceAtCell(target.x, target.y);

        if (version == revision) agentCells[id] = target;
    }

    // aplica el estado final sin volver a reproducir efectos
    private void ApplySnapshot(SimulationData state)
    {
        foreach (EdgeData edge in state.edges)
            Controls.ApplyEdgeState(edge.rowA, edge.columnA, edge.rowB, edge.columnB, edge.state);

        foreach (AgentData agent in state.agents)
        {
            PlaceAgent(agent.id, new Vector2Int(agent.row, agent.column));
            Controls.GetAstronaut(agent.id)?.SetCarryingAlien(agent.carryingAlien);
        }

        var missingPoints = new HashSet<int>(pointIds);
        foreach (PointOfInterestData point in state.pointsOfInterest)
        {
            Points.PlacePDI(point.id, FloorPosition(new Vector2Int(point.row, point.column)));
            pointIds.Add(point.id);
            missingPoints.Remove(point.id);
        }
        foreach (int id in missingPoints) RemovePoint(id);

        var missingHazards = new HashSet<Vector2Int>(hazardTypes.Keys);
        foreach (HazardData hazard in state.hazards)
        {
            Vector2Int cell = new Vector2Int(hazard.row, hazard.column);
            PlaceHazard(cell, hazard.type);
            missingHazards.Remove(cell);
        }
        foreach (Vector2Int cell in missingHazards) RemoveHazard(cell, false);

        displayedCounters = state.counters;
        Controls.controlBoard.UpdateRescued(state.counters.rescued);
        Controls.controlBoard.UpdateLost(state.counters.lost);
        Controls.controlBoard.UpdateDamage(state.counters.structuralDamage);
    }

    // coloca al astronauta sin interpolar un traslado
    private void PlaceAgent(int id, Vector2Int cell)
    {
        Controls.GetAstronaut(id)?.PlaceAtCell(cell.x, cell.y);
        agentCells[id] = cell;
    }

    // mantiene una sola representación del peligro por casilla
    private void PlaceHazard(Vector2Int cell, string type)
    {
        if (type == "meteorite") Hazards.PlaceMeteorite(cell, FloorPosition(cell));
        else if (type == "radiation") Hazards.PlaceRadiation(cell, FloorPosition(cell));
        else return;

        hazardTypes[cell] = type;
    }

    // separa la retirada de un evento de la corrección del estado final
    private void RemoveHazard(Vector2Int cell, bool playEffect)
    {
        if (!hazardTypes.TryGetValue(cell, out string type)) return;

        if (!playEffect) Hazards.RemoveHazardAt(cell);
        else if (type == "meteorite") Hazards.RemoveMeteorite(cell);
        else Hazards.RemoveRadiation(cell);
        hazardTypes.Remove(cell);
    }

    // elimina una señal de la escena y de la lista de puntos visibles
    private void RemovePoint(int id)
    {
        Points.RemovePDI(id);
        pointIds.Remove(id);
    }

    // eleva el efecto hasta la superficie visual del piso
    private Vector3 FloorPosition(Vector2Int cell)
    {
        return BoardCoordinates.GetWorldPosition(cell.x, cell.y) + Vector3.up * 0.051f;
    }
}
