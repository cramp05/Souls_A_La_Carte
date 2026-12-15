using UnityEngine;
using UnityEngine.AI;

public class CustomerAI : MonoBehaviour
{
    private NavMeshAgent _agent;
    private Transform _targetSeat;
    private bool _hasSeated = false;

    void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
    }

    // El Spawner llamará a esta función nada más crear la cápsula
    public void AssignSeat(Transform seat)
    {
        _targetSeat = seat;
        _agent.SetDestination(_targetSeat.position);
    }

    void Update()
    {
        if (_hasSeated || _targetSeat == null) return;

        // Comprobamos si ya ha llegado a su silla
        if (!_agent.pathPending && _agent.remainingDistance <= 0.3f)
        {
            _hasSeated = true;
            _agent.isStopped = true; // Detiene el movimiento por completo

            // Opcional: orienta la cápsula mirando hacia donde mire el punto de la silla
            transform.rotation = _targetSeat.rotation;
        }
    }
}