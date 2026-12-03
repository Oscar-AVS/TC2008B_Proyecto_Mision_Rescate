using UnityEngine;

public class VictimZonesController : MonoBehaviour
{
    // modelo y espacios ordenados por número
    public GameObject alienPrefab;
    public Transform[] rescuedSpots;
    public Transform[] lostSpots;
    public float victimScale = 0.7f;

    private GameObject[] rescuedAliens;
    private GameObject[] lostAliens;

    // muestra a los rescatados de pie
    public void UpdateRescued(int count)
    {
        rescuedAliens ??= new GameObject[rescuedSpots.Length];
        UpdateSpots(count, rescuedSpots, rescuedAliens, Quaternion.identity);
    }

    // muestra a los fallecidos acostados
    public void UpdateLost(int count)
    {
        lostAliens ??= new GameObject[lostSpots.Length];
        UpdateSpots(count, lostSpots, lostAliens, Quaternion.Euler(90f, 0f, 0f));
    }

    // conserva los ocupantes que ya están en su espacio
    private void UpdateSpots(int count, Transform[] spots, GameObject[] aliens, Quaternion pose)
    {
        for (int i = 0; i < spots.Length; i++)
        {
            if (i < count && aliens[i] == null)
                aliens[i] = PlaceAlien(spots[i], pose);
            else if (i >= count && aliens[i] != null)
            {
                aliens[i].SetActive(false);
                Destroy(aliens[i]);
                aliens[i] = null;
            }
        }
    }

    // centra el modelo y apoya su base sobre la plataforma
    private GameObject PlaceAlien(Transform spot, Quaternion pose)
    {
        GameObject alien = Instantiate(alienPrefab, spot.position, spot.rotation * pose, spot);
        alien.transform.localScale *= victimScale;

        Renderer[] renderers = alien.GetComponentsInChildren<Renderer>();
        Bounds bounds = renderers[0].bounds;
        foreach (Renderer modelRenderer in renderers)
            bounds.Encapsulate(modelRenderer.bounds);

        Vector3 support = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        alien.transform.position += spot.position - support;
        return alien;
    }
}
