using UnityEngine;

public class DestroyPlantVisual : MonoBehaviour
{
    [SerializeField] DestroyingPlant destroingPlant;
    [SerializeField] GameObject destroyPlantEffect;

    private void Start()
    {
        destroingPlant.OnDestroyPlant += DestroingPlant_OnDestroyPlant;
    }

    private void OnDestroy()
    {
        destroingPlant.OnDestroyPlant -= DestroingPlant_OnDestroyPlant;
    }

    private void DestroingPlant_OnDestroyPlant(object sender, System.EventArgs e)
    {
        showDestroyEffect();
    }

    void showDestroyEffect()
    {
        Instantiate(destroyPlantEffect, destroingPlant.transform.position, Quaternion.identity);
    }
}
