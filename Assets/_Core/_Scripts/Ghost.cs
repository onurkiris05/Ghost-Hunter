using UnityEngine;
using UnityEngine.AI;

public class Ghost : MonoBehaviour
{
    [SerializeField]
    private float _speed;

    private NavMeshAgent _navMeshAgent;
    private Animator _animator;

    void Start()
    {
        _animator = GetComponent<Animator>();
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _navMeshAgent.speed = _speed;
    }

    void Update()
    {
        if (!_navMeshAgent.enabled)
            return;

        _navMeshAgent.SetDestination(Camera.main.transform.position);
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
}
