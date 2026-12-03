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
    public SimulationEventData[] events;

    // resultado de flask: none, win o lose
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

    // el estado completo solo incluye puntos ocultos
    public string state;
}

[Serializable]
public class HazardData
{
    public int row;
    public int column;

    // tipo de peligro: meteorite o radiation
    public string type;
}

[Serializable]
public class CounterData
{
    public int rescued;
    public int lost;
    public int structuralDamage;
}

[Serializable]
public class SimulationEventData
{
    // el modelo usa col para las coordenadas de eventos
    public string tipo;
    public int id;
    public int row;
    public int col;
    public int count;
    public int dado1;
    public int dado2;
    public ExplosionStepData[] pasos;
}

[Serializable]
public class ExplosionStepData
{
    public bool esPared;
    public int[] c1;
    public int[] c2;
    public int row;
    public int col;
    public int estadoNuevo;
}
