using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Ghost : MonoBehaviour, IEnemy
{
    [SerializeField]
    private float _speed;

    [SerializeField]
    private float _collectDistance = 0.2f;

    private NavMeshAgent _navMeshAgent;
    private Animator _animator;
    private CollectableManager _collectableManager;
    private List<ICollectable> _collectableItems = new();
    private ICollectable _closestItem;

    void Start()
    {
        _animator = GetComponent<Animator>();
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _navMeshAgent.speed = _speed;
    }

    void Update()
    {
        if (!_navMeshAgent.enabled || !_collectableManager)
            return;

        SetDestination();
        ProcessCollectableIfInRange();
    }

    public void Kill()
    {
        _animator.SetTrigger("Death");
        _navMeshAgent.enabled = false;
    }

    public void Destroy()
    {
        Destroy(gameObject);
    }

    public void Init(CollectableManager collectableManager)
    {
        _collectableManager = collectableManager;
        _collectableManager.OnCollectableDestroyed += HandleCollectableDestroyed;
    }

    private void SetDestination()
    {
        _collectableItems = _collectableManager.Collectables;
        if (_collectableItems.Count == 0)
        {
            _navMeshAgent.enabled = false;
            return;
        }

        float closestDistance = float.MaxValue;

        foreach (var item in _collectableItems)
        {
            float distance = Vector3.Distance(transform.position, item.GetPosition());
            if (distance < closestDistance)
            {
                closestDistance = distance;
                _closestItem = item;
            }
        }

        _navMeshAgent.SetDestination(_closestItem.GetPosition());
    }

    private void ProcessCollectableIfInRange()
    {
        if (_closestItem == null)
            return;

        float distanceToItem = Vector3.Distance(transform.position, _closestItem.GetPosition());
        if (distanceToItem <= _collectDistance)
        {
            _collectableManager.OnCollect(_closestItem);
        }
    }

    private void HandleCollectableDestroyed(ICollectable item)
    {
        if (item == _closestItem)
        {
            _closestItem = null;
        }
    }
}
