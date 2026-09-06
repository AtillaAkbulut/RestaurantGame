using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private CustomerController customerPrefab;

    [Header("Restaurant")]
    [SerializeField] private RestaurantTableRegistry tableRegistry;
    [SerializeField] private OrderManager orderManager;
    [SerializeField] private Wallet wallet;

    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform exitPoint;

    private bool spawningEnabled = true;

    [ContextMenu("Spawn Customer")]
    public void SpawnCustomer()
    {

        if (!spawningEnabled)
            return;

        CustomerController customer =
            Instantiate(
                customerPrefab,
                spawnPoint.position,
                spawnPoint.rotation
            );

        customer.Initialize(
            tableRegistry,
            exitPoint,
            orderManager,
            wallet
        );
    }

    public void SetSpawningEnabled(bool enabled)
    {
        spawningEnabled = enabled;
    }
}