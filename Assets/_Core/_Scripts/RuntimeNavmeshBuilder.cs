using System.Collections;
using System.Collections.Generic;
using Meta.XR.MRUtilityKit;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class RuntimeNavmeshBuilder : MonoBehaviour
{
    private NavMeshSurface _navMeshSurface;

    void Start()
    {
        _navMeshSurface = GetComponent<NavMeshSurface>();
        MRUK.Instance.RegisterSceneLoadedCallback(BuildNavMesh);
    }

    private void BuildNavMesh()
    {
        StartCoroutine(BuildNavMeshRoutine());
    }

    private IEnumerator BuildNavMeshRoutine()
    {
        yield return new WaitForEndOfFrame();
        _navMeshSurface.BuildNavMesh();
    }
}
