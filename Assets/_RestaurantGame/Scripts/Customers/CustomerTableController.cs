using System.Collections;
using UnityEngine;

public class CustomerTableController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CustomerNavigationController navigation;
    [SerializeField] private CustomerAnimationController animationController;

    [Header("Table Search")]
    [SerializeField] private float tableSearchInterval = 0.5f;

    [Header("Seating")]
    [SerializeField] private float sitAnimationDuration = 1f;
    [SerializeField] private float standUpAnimationDuration = 1f;

    [Header("Dirty Table")]
    [SerializeField] private float dirtyTablePatience = 30f;

    private CustomerController customerController;

    private RestaurantTableRegistry tableRegistry;
    private RestaurantTable currentTable;

    private Vector3 sitStartPosition;
    private Quaternion sitStartRotation;

    private float tableSearchTimer;


    public RestaurantTable CurrentTable =>
    currentTable;

    public bool HasTable =>
        currentTable != null;

    public Vector3 SitStartPosition =>
        sitStartPosition;

    public Quaternion SitStartRotation =>
        sitStartRotation;

    public float TableSearchInterval =>
        tableSearchInterval;

    public float DirtyTablePatience =>
        dirtyTablePatience;

    public float StandUpAnimationDuration =>
        standUpAnimationDuration;

    private void Awake()
    {
        customerController =
            GetComponent<CustomerController>();

        if (navigation == null)
        {
            navigation =
                GetComponent<CustomerNavigationController>();
        }

        if (animationController == null)
        {
            animationController =
                GetComponent<CustomerAnimationController>();
        }
    }

    public void Initialize(
        RestaurantTableRegistry registry)
    {
        tableRegistry = registry;
    }

    public bool TryFindTable()
    {
        if (tableRegistry == null)
            return false;

        RestaurantTable table =
            tableRegistry.FindBestAvailableTable(
                transform.position
            );

        if (table == null)
            return false;

        if (!table.TryReserve(customerController))
            return false;

        currentTable = table;

        return true;
    }

    public void MoveToCurrentTable()
    {
        if (currentTable == null ||
            navigation == null)
        {
            return;
        }

        navigation.MoveTo(
            currentTable.ApproachPoint.position
        );
    }

    public bool HasReachedTable()
    {
        if (currentTable == null || navigation == null)
        {
            Debug.LogWarning("TABLE: Table veya Navigation NULL!");
            return false;
        }

        bool reached = navigation.HasReachedDestination();

        Debug.Log(
            $"TABLE: Reached={reached}, " +
            $"Distance={Vector3.Distance(transform.position, currentTable.ApproachPoint.position):F2}"
        );

        return reached;
    }

    public IEnumerator SitRoutine()
    {
        if (currentTable == null)
            yield break;

        navigation?.DisableAgent();

        sitStartPosition =
            transform.position;

        sitStartRotation =
            transform.rotation;

        Vector3 targetPosition =
            currentTable.SeatPoint.position;

        Quaternion targetRotation =
            currentTable.SeatPoint.rotation;

        // Animasyonu daha en baþta baþlat.
        if (animationController != null)
        {
            Debug.Log("CUSTOMER: SetSeated(true) çaðrýldý!");
            animationController.SetSeated(true);
        }

        float elapsed = 0f;

        while (elapsed < sitAnimationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / sitAnimationDuration
            );

            t = Mathf.SmoothStep(
                0f,
                1f,
                t
            );

            transform.position =
                Vector3.Lerp(
                    sitStartPosition,
                    targetPosition,
                    t
                );

            transform.rotation =
                Quaternion.Slerp(
                    sitStartRotation,
                    targetRotation,
                    t
                );

            yield return null;
        }

        transform.position =
            targetPosition;

        transform.rotation =
            targetRotation;

        currentTable.MarkOccupied(
            customerController
        );
    }

    public IEnumerator StandUpRoutine()
    {
        if (currentTable == null)
            yield break;

        animationController?.SetSeated(false);
        animationController?.PlayStandUp();

        Vector3 startPosition =
            transform.position;

        Quaternion startRotation =
            transform.rotation;

        Vector3 targetPosition =
            sitStartPosition;

        Quaternion targetRotation =
            sitStartRotation *
            Quaternion.Euler(
                0f,
                -90f,
                0f
            );

        float elapsed = 0f;

        while (elapsed <
               standUpAnimationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed /
                standUpAnimationDuration
            );

            t = Mathf.SmoothStep(
                0f,
                1f,
                t
            );

            transform.position =
                Vector3.Lerp(
                    startPosition,
                    targetPosition,
                    t
                );

            transform.rotation =
                Quaternion.Slerp(
                    startRotation,
                    targetRotation,
                    t
                );

            yield return null;
        }

        transform.position =
            targetPosition;

        transform.rotation =
            targetRotation;
    }

    public void ReleaseTable()
    {
        if (currentTable == null)
            return;

        currentTable.ReleaseCustomer();
        currentTable = null;
    }

    public bool IsCurrentTableDirty()
    {
        if (currentTable == null)
            return false;

        return currentTable.IsDirty;
    }
}