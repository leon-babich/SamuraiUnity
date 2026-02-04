using UnityEngine;
using NavMeshPlus.Components;

public class NavMeshMenegment : MonoBehaviour
{
    public static NavMeshMenegment Instance { get; private set; }

    NavMeshSurface navMeshSurface;

    private void Awake()
    {
        Instance = this;
        navMeshSurface = GetComponent<NavMeshSurface>();
        navMeshSurface.hideEditorLogs = true;
    }

    public void BakeNavMesh()
    {
        navMeshSurface.BuildNavMesh();
    }
}
