using UnityEngine;

public class DeleteBushEffect : MonoBehaviour
{
    ParticleSystem ps;

    private void Awake()
    {
        ps = GetComponent<ParticleSystem>();
    }

    void Update()
    {
        if(ps && !ps.IsAlive()) {
            destroyEffect();
        }
    }

    void destroyEffect()
    {
        Destroy(this.gameObject);
    }
}
