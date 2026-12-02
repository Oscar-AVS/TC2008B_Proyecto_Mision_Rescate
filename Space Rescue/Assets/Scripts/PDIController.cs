using System.Collections.Generic;
using UnityEngine;

public class PDIController : MonoBehaviour
{
    // prefabs para los tres estados del punto de interés
    public GameObject pdiPrefab;
    public GameObject alienPrefab;
    public GameObject falseAlarmPrefab;

    private class Point
    {
        public GameObject prefab;
        public GameObject instance;
    }

    // cada identificador tiene una sola representación activa
    private readonly Dictionary<int, Point> points = new Dictionary<int, Point>();

    // coloca una cápsula nueva en coordenadas del mundo
    public void PlacePDI(int id, Vector3 position)
    {
        if (points.ContainsKey(id)) return;

        points.Add(id, new Point
        {
            prefab = pdiPrefab,
            instance = Instantiate(pdiPrefab, position, Quaternion.identity, transform)
        });
    }

    // sustituye la cápsula por una víctima
    public void RevealVictim(int id)
    {
        Reveal(id, alienPrefab);
    }

    // muestra la cápsula abierta y vacía
    public void RevealFalseAlarm(int id)
    {
        Reveal(id, falseAlarmPrefab);
    }

    // retira el punto o su resultado cuando se solicita
    public void RemovePDI(int id)
    {
        if (!points.TryGetValue(id, out Point point)) return;

        RemoveInstance(point.instance);
        points.Remove(id);
    }

    // elimina todas las instancias para empezar de nuevo
    public void ClearPDIs()
    {
        foreach (Point point in points.Values)
            RemoveInstance(point.instance);

        points.Clear();
    }

    // cambia la representación en el mismo lugar
    private void Reveal(int id, GameObject prefab)
    {
        if (!points.TryGetValue(id, out Point point) || point.prefab == prefab) return;

        Vector3 position = point.instance.transform.position;
        RemoveInstance(point.instance);
        point.prefab = prefab;
        point.instance = Instantiate(prefab, position, Quaternion.identity, transform);
    }

    // oculta la instancia antes de eliminarla al final del cuadro
    private void RemoveInstance(GameObject instance)
    {
        instance.SetActive(false);
        Destroy(instance);
    }
}
