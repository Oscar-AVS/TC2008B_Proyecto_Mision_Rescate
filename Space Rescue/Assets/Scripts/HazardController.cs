using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HazardController : MonoBehaviour
{
    // prefabs de peligros y efectos que muestra la escena
    public GameObject meteoritePrefab;
    public GameObject radiationPrefab;
    public GameObject radiationExplosionPrefab;
    public GameObject radiationRemovalPrefab;
    public GameObject meteoriteRemovalPrefab;

    // guarda el prefab y su instancia por fila y columna
    private readonly Dictionary<Vector2Int, (GameObject prefab, GameObject instance)> hazards = new();
    private readonly Dictionary<Vector2Int, (GameObject prefab, GameObject instance)> effects = new();

    // coloca un meteorito en la posición recibida
    public void PlaceMeteorite(Vector2Int cell, Vector3 position)
    {
        ShowVisual(hazards, cell, position, meteoritePrefab);
    }

    // coloca radiación en la posición recibida
    public void PlaceRadiation(Vector2Int cell, Vector3 position)
    {
        ShowVisual(hazards, cell, position, radiationPrefab);
    }

    // reemplaza un meteorito por radiación en el mismo lugar
    public void ReplaceMeteoriteWithRadiation(Vector2Int cell)
    {
        if (!hazards.TryGetValue(cell, out var hazard) || hazard.prefab != meteoritePrefab) return;

        PlaceRadiation(cell, hazard.instance.transform.position);
    }

    // muestra una explosión sin cambiar el peligro de la casilla
    public void PlayRadiationExplosion(Vector2Int cell, Vector3 position)
    {
        PlayEffect(cell, position, radiationExplosionPrefab);
    }

    // retira la radiación y muestra su efecto de eliminación
    public void RemoveRadiation(Vector2Int cell)
    {
        RemoveHazard(cell, radiationPrefab, radiationRemovalPrefab);
    }

    // retira el meteorito y muestra su efecto de eliminación
    public void RemoveMeteorite(Vector2Int cell)
    {
        RemoveHazard(cell, meteoritePrefab, meteoriteRemovalPrefab);
    }

    // indica si queda algún efecto temporal en reproducción
    public bool HasActiveEffects => effects.Count > 0;

    // retira un peligro al sincronizar el tablero
    public void RemoveHazardAt(Vector2Int cell)
    {
        if (!hazards.TryGetValue(cell, out var hazard)) return;

        RemoveInstance(hazard.instance);
        hazards.Remove(cell);
    }

    // limpia todos los peligros y efectos al reiniciar
    public void ClearHazards()
    {
        StopAllCoroutines();
        foreach (var hazard in hazards.Values)
            RemoveInstance(hazard.instance);
        foreach (var effect in effects.Values)
            RemoveInstance(effect.instance);

        hazards.Clear();
        effects.Clear();
    }

    // solo retira el tipo de peligro que se indicó
    private void RemoveHazard(Vector2Int cell, GameObject prefab, GameObject removalEffect)
    {
        if (!hazards.TryGetValue(cell, out var hazard) || hazard.prefab != prefab) return;

        Vector3 position = hazard.instance.transform.position;
        RemoveHazardAt(cell);
        PlayEffect(cell, position, removalEffect);
    }

    // reutiliza la casilla y evita repetir el mismo estado
    private GameObject ShowVisual(Dictionary<Vector2Int, (GameObject prefab, GameObject instance)> visuals, Vector2Int cell, Vector3 position, GameObject prefab)
    {
        if (visuals.TryGetValue(cell, out var previous))
        {
            if (previous.prefab == prefab) return null;
            RemoveInstance(previous.instance);
        }

        GameObject instance = Instantiate(prefab, position, Quaternion.identity, transform);
        visuals[cell] = (prefab, instance);
        return instance;
    }

    // inicia un efecto temporal por casilla
    private void PlayEffect(Vector2Int cell, Vector3 position, GameObject prefab)
    {
        GameObject instance = ShowVisual(effects, cell, position, prefab);
        if (instance != null)
            StartCoroutine(WaitForEffect(cell, instance));
    }

    // espera a que terminen las partículas, incluso si se pausa el juego
    private IEnumerator WaitForEffect(Vector2Int cell, GameObject instance)
    {
        ParticleSystem[] particles = instance.GetComponentsInChildren<ParticleSystem>();
        yield return null;
        while (instance != null && instance.activeSelf && Array.Exists(particles, particle => particle.IsAlive(false)))
            yield return null;

        if (instance == null || !instance.activeSelf) yield break;

        effects.Remove(cell);
        RemoveInstance(instance);
    }

    // oculta la instancia antes de que unity la elimine
    private void RemoveInstance(GameObject instance)
    {
        instance.SetActive(false);
        Destroy(instance);
    }
}
