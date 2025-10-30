using System;
using System.Collections;
using System.Collections.Generic;
using Meta.XR.MRUtilityKit;
using UnityEngine;

public class CollectableManager : MonoBehaviour
{
    [SerializeField]
    private GameManager gameManager;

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

    public List<ICollectable> Collectables => _collectables;
    public event Action<ICollectable> OnCollectableDestroyed;

    private List<ICollectable> _collectables = new();

    void Start()
    {
        MRUK.Instance.RegisterSceneLoadedCallback(SpawnCollectables);
    }

    public void OnCollect(ICollectable collectable)
    {
        if (_collectables.Contains(collectable))
            _collectables.Remove(collectable);

        OnCollectableDestroyed?.Invoke(collectable);
        collectable.Destroy();
        CheckCollectableCount();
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

        for (int attempts = 0; attempts < spawnTryCount; attempts++)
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
                GameObject go = Instantiate(
                    collectablePrefab,
                    randomPositionNormalOffset,
                    Quaternion.identity
                );

                if (go.TryGetComponent(out ICollectable collectable))
                {
                    _collectables.Add(collectable);
                    break;
                }
            }
        }
    }

    private void CheckCollectableCount()
    {
        if (_collectables.Count == 0)
            gameManager.OnCollectableFinished();
    }
}
