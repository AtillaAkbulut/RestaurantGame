using UnityEngine;

public class CoverPoint : MonoBehaviour
{

    [Header("Cover")]
    [SerializeField] private Transform coverFacing;
    [SerializeField] private Transform peekPoint;


    private EnemyController occupant;

    private CoverRegistry registry;
    public bool IsOccupied => occupant != null;
    public EnemyController Occupant => occupant;

    public Transform PeekPoint => peekPoint;
    public Vector3 Position => transform.position;


    public Vector3 CoverDirection
    {
        get
        {
            if (coverFacing != null)
                return coverFacing.forward;

            return transform.forward;
        }
    }

    private void Awake()
    {
        registry =
            FindFirstObjectByType<CoverRegistry>();
    }

    private void OnEnable()
    {
        if (registry == null)
        {
            registry =
                FindFirstObjectByType<CoverRegistry>();
        }

        if (registry != null)
            registry.Register(this);
    }

    private void OnDisable()
    {
        if (registry != null)
            registry.Unregister(this);
    }

    public bool TryReserve(EnemyController enemy)
    {
        if (enemy == null)
            return false;

        if (IsOccupied)
            return false;

        occupant = enemy;
        return true;
    }

    public void Release(EnemyController enemy)
    {
        if (occupant != enemy)
            return;

        occupant = null;
    }

    public void ForceRelease()
    {
        occupant = null;
    }
}