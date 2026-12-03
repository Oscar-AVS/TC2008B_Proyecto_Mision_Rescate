using System;
using UnityEngine;

public static class BoardCoordinates
{
    public const int RowCount = 6;
    public const int ColumnCount = 8;
    public const float CellSize = 4f;

    // centro de la primera casilla en la escena
    private static readonly Vector3 Origin = new Vector3(-14f, 0f, 10f);

    // comprueba que la fila y la columna estén dentro del tablero
    public static bool IsValid(int row, int column)
    {
        return row >= 0 && row < RowCount && column >= 0 && column < ColumnCount;
    }

    // devuelve el centro de la casilla en coordenadas de unity
    public static Vector3 GetWorldPosition(int row, int column)
    {
        if (row < 0 || row >= RowCount)
            throw new ArgumentOutOfRangeException(nameof(row));
        if (column < 0 || column >= ColumnCount)
            throw new ArgumentOutOfRangeException(nameof(column));

        return Origin + new Vector3(column * CellSize, 0f, -row * CellSize);
    }

    // calcula el centro del borde entre dos casillas vecinas
    public static bool TryGetEdgeCenter(int rowA, int columnA, int rowB, int columnB, out Vector3 center)
    {
        center = Vector3.zero;

        // usa una casilla interior como punto de partida
        if (!IsValid(rowA, columnA))
        {
            (rowA, rowB) = (rowB, rowA);
            (columnA, columnB) = (columnB, columnA);
        }

        if (!IsValid(rowA, columnA)) return false;

        bool neighboringRows = columnA == columnB && (rowB == rowA - 1 || rowB == rowA + 1);
        bool neighboringColumns = rowA == rowB && (columnB == columnA - 1 || columnB == columnA + 1);
        if (!neighboringRows && !neighboringColumns) return false;

        center = GetWorldPosition(rowA, columnA) +
            new Vector3(columnB - columnA, 0f, rowA - rowB) * (CellSize / 2f);
        return true;
    }
}
