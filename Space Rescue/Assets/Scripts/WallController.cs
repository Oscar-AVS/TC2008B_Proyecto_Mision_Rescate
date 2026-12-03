using UnityEngine;

public class WallController : MonoBehaviour
{
    // número de la pared en el tablero
    [Range(1, 38)] public int wallId;

    // modelo y collider de la pared normal
    public GameObject normalModel;
    public BoxCollider normalCollider;
    public GameObject damagedWallPrefab;
    public GameObject destroyedWallPrefab;

    private GameObject damagedWall;
    private GameObject destroyedWall;
    private int currentState;

    // recibe el estado de la pared: normal, dañada o destruida
    public void SetState(int state)
    {
        if (state < 0 || state > 2 || state == currentState) return;

        if (state == 1 && damagedWall == null)
            damagedWall = CreateVariant(damagedWallPrefab);
        if (state == 2 && destroyedWall == null)
            destroyedWall = CreateVariant(destroyedWallPrefab);

        normalModel.SetActive(state == 0);
        normalCollider.enabled = state == 0;
        if (damagedWall != null) damagedWall.SetActive(state == 1);
        if (destroyedWall != null) destroyedWall.SetActive(state == 2);

        currentState = state;
    }

    // devuelve el estado que se muestra en la escena
    public int GetState()
    {
        return currentState;
    }

    // restaura la pared normal con la que comienza la escena
    public void ResetWall()
    {
        SetState(0);
    }

    // alinea la variante con la pared existente
    private GameObject CreateVariant(GameObject prefab)
    {
        GameObject variant = Instantiate(prefab, transform, false);
        variant.transform.localPosition = Vector3.zero;
        variant.transform.localRotation = Quaternion.identity;
        variant.transform.localScale = Vector3.one;
        // conserva los ajustes de posición de cada segmento
        Transform model = variant.transform.Find(normalModel.name);
        if (prefab == destroyedWallPrefab)
            variant.transform.Find("Fragments").localPosition += normalModel.transform.localPosition - model.localPosition;

        model.localPosition = normalModel.transform.localPosition;
        model.localRotation = normalModel.transform.localRotation;
        model.localScale = normalModel.transform.localScale;

        BoxCollider variantCollider = variant.GetComponent<BoxCollider>();
        variantCollider.center = normalCollider.center;
        variantCollider.size = normalCollider.size;
        return variant;
    }
}
