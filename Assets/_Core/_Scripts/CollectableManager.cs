using System;
using System.Collections;
using System.Collections.Generic;
using Meta.XR.MRUtilityKit;
using UnityEngine;

public class CollectableManager : MonoBehaviour
{
    [SerializeField]
    GameObject collectablePrefab;

    [SerializeField]
    private int spawnCount = 1;

    [SerializeField]
    private float spawnHeight = 1f;

    [SerializeField]
    private int spawnTryCount = 100;

    [SerializeField]
    private float spawnEdgeDistance = 1f;

    [SerializeField]
    private float normalOffset = 1f;

    private List<GameObject> _collectables = new();

    void Start()
    {
        MRUK.Instance.RegisterSceneLoadedCallback(SpawnCollectables);
    }

    private void SpawnCollectables()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            SpawnSingleCollectable();
        }
    }

    private void SpawnSingleCollectable()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();

        int attempts = 0;
        while (attempts < spawnTryCount)
        {
            bool success = room.GenerateRandomPositionOnSurface(
                MRUK.SurfaceType.FACING_UP,
                spawnEdgeDistance,
                LabelFilter.Included(MRUKAnchor.SceneLabels.FLOOR),
                out Vector3 pos,
                out Vector3 normal
            );

            if (success)
            {
                Vector3 randomPositionNormalOffset = pos + normal * normalOffset;
                randomPositionNormalOffset.y = spawnHeight;
                GameObject collectable = Instantiate(
                    collectablePrefab,
                    randomPositionNormalOffset,
                    Quaternion.identity
                );
                _collectables.Add(collectable);
            }
            else
            {
                attempts++;
            }
        }
    }
}
