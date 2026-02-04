using UnityEngine;
using System;

public class DestroyingPlant : MonoBehaviour
{
    public event EventHandler OnDestroyPlant;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<Sword>(out Sword sword)) {
            OnDestroyPlant?.Invoke(this, EventArgs.Empty);
            Destroy(this.gameObject);

            NavMeshMenegment.Instance.BakeNavMesh();
        }
    }
}
