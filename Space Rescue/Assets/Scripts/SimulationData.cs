using System;

[Serializable]
public class SimulationData
{
    // estado general y turno de la simulación
    public string status;
    public int turn;
    public AgentData[] agents;
    public EdgeData[] edges;
    public PointOfInterestData[] pointsOfInterest;
    public HazardData[] hazards;
    public CounterData counters;

    // resultado provisional: none, win o lose
    public string result;
}

[Serializable]
public class AgentData
{
    // identificador del astronauta y casilla actual
    public int id;
    public int row;
    public int column;
    public bool carryingAlien;
}

[Serializable]
public class EdgeData
{
    // los bordes exteriores usan la coordenada vecina fuera del tablero
    public int rowA;
    public int columnA;
    public int rowB;
    public int columnB;

    public string type;

    // códigos de python: 0 libre, 1 pared intacta, 2 compuerta cerrada
    // 3 compuerta abierta, 4 pared dañada
    public int state;
}

[Serializable]
public class PointOfInterestData
{
    public int id;
    public int row;
    public int column;

    // estado provisional: hidden, victim o falseAlarm
    public string state;
}

[Serializable]
public class HazardData
{
    public int row;
    public int column;

    // tipo provisional: meteorite o radiation
    public string type;
}

[Serializable]
public class CounterData
{
    public int rescued;
    public int lost;
    public int structuralDamage;
}
