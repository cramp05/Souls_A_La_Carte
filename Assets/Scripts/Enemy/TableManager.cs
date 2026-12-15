using System.Collections.Generic;
using UnityEngine;

public class TableManager : MonoBehaviour
{
    [Header("Configuración de Spawn")]
    [SerializeField] private CustomerAI _customerPrefab;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private float _spawnInterval = 4f; // Segundos entre cada cápsula

    [Header("Mesas / Sillas")]
    [SerializeField] private List<Transform> _availableSeats = new List<Transform>();

    private float _timer;

    void Start()
    {
        // Opcional: que aparezca el primero nada más empezar
        SpawnCustomer();
    }

    void Update()
    {
        // Si ya no quedan sillas libres, dejamos de generar cápsulas
        if (_availableSeats.Count == 0) return;

        _timer += Time.deltaTime;

        if (_timer >= _spawnInterval)
        {
            _timer = 0f;
            SpawnCustomer();
        }
    }

    void SpawnCustomer()
    {
        if (_availableSeats.Count == 0) return;

        // 1. Elegimos una silla aleatoria de las que quedan libres
        int randomIndex = Random.Range(0, _availableSeats.Count);
        Transform chosenSeat = _availableSeats[randomIndex];

        // 2. La eliminamos de la lista de libres para que ningún otro la elija
        _availableSeats.RemoveAt(randomIndex);

        // 3. Instanciamos la cápsula en el SpawnPoint y le asignamos su silla
        CustomerAI newCustomer = Instantiate(_customerPrefab, _spawnPoint.position, _spawnPoint.rotation);
        newCustomer.AssignSeat(chosenSeat);
    }
}