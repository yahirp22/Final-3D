using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
    [SerializeField] private float _interactDistance = 5.0f;
    [SerializeField] private float _runDistance = 5.0f;
    [SerializeField] private Animator _animator;
    [SerializeField] private NavMeshAgent _navAgent;
    [SerializeField] private GameObject _explosionVFX;

    private Transform _playerTransform;
    private bool _wasCaptured;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            _playerTransform = player.transform;
        }

        if (_navAgent == null || _navAgent.gameObject != gameObject)
        {
            _navAgent = GetComponent<NavMeshAgent>();
            if (_navAgent == null)
            {
                _navAgent = gameObject.AddComponent<NavMeshAgent>();
            }

            _navAgent.radius = 0.5f;
            _navAgent.height = 0.75f;
            _navAgent.speed = 3.5f;
            _navAgent.acceleration = 8.0f;
        }

        if (_navAgent != null)
        {
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 5.0f,
                NavMesh.AllAreas))
            {
                transform.position = hit.position;
                _navAgent.enabled = true;
                _navAgent.Warp(hit.position);
            }
        }
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        if (_playerTransform != null &&
            Vector3.Distance(transform.position, _playerTransform.position) <= _interactDistance &&
            _navAgent.isOnNavMesh)
        {
            _navAgent.SetDestination(GetPositionAwayFromPlayer());
        }

        if (_animator != null)
        {
            _animator.SetBool("running", _navAgent != null &&
                _navAgent.velocity.magnitude > 0.0f);
        }
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private Vector3 GetPositionAwayFromPlayer()
    {
        Vector3 awayFromPlayer = transform.position +
            (transform.position - _playerTransform.position).normalized * _runDistance;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(awayFromPlayer, out hit, 1.0f, NavMesh.AllAreas))
        {
            return hit.position;
        }
        return transform.position;
    }
    
    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    public void PickUp ()
    {
        _wasCaptured = true;
        if (_navAgent != null)
        {
            _navAgent.enabled = false;
        }
        enabled = false;
        if (_animator != null)
        {
            _animator.SetBool("trapped", true);
        }
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter(Collision collision)
    {
        if (_wasCaptured)
        {
            Instantiate(_explosionVFX, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
