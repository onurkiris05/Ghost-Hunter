using System;
using System.Collections;
using System.Collections.Generic;
using Meta.XR.MRUtilityKit;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField]
    private CollectableManager collectableManager;

    [SerializeField]
    private GameObject enemyPrefab;

    [SerializeField]
    private float spawnInterval = 2f;

    [SerializeField]
    private float spawnEdgeDistance = 1f;

    [SerializeField]
    private float normalOffset = 0f;

    [SerializeField]
    private int spawnTryCount = 100;

    [SerializeField]
    private MRUKAnchor.SceneLabels spawnLabels;

    private float _timer;

    void Start() { }

    void Update()
    {
        if (!MRUK.Instance || !MRUK.Instance.IsInitialized)
            return;

        _timer += Time.deltaTime;
        if (_timer >= spawnInterval)
        {
            SpawnEnemy();
            _timer = 0f;
        }
    }

    private void SpawnEnemy()
    {
        MRUKRoom room = MRUK.Instance.GetCurrentRoom();

        int attempts = 0;
        while (attempts < spawnTryCount)
        {
            bool success = room.GenerateRandomPositionOnSurface(
                MRUK.SurfaceType.VERTICAL,
                spawnEdgeDistance,
                LabelFilter.Included(spawnLabels),
                out Vector3 pos,
                out Vector3 normal
            );

            if (success)
            {
                Vector3 randomPositionNormalOffset = pos + normal * normalOffset;
                randomPositionNormalOffset.y = 0f;
                GameObject go = Instantiate(
                    enemyPrefab,
                    randomPositionNormalOffset,
                    Quaternion.identity
                );

                if (go.TryGetComponent(out IEnemy enemy))
                {
                    enemy.Init(collectableManager);
                    break;
                }
            }
            else
            {
                attempts++;
            }
        }
    }
}
