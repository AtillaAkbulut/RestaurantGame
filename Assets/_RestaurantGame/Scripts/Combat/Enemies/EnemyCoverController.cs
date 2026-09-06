using UnityEngine;

public class EnemyCoverController : MonoBehaviour
{
    [Header("References")]

    private EnemyController enemyController;

    [SerializeField]
    private CoverRegistry coverRegistry;

    [SerializeField]
    private EnemyNavigationController navigation;

    [SerializeField]
    private EnemyCombatController combat;

    [Header("Cover")]
    [SerializeField]
    private float coverArrivalDistance = 0.25f;

    [Header("Cover Combat")]
    [SerializeField]
    private float coverHideDuration = 1.5f;

    [SerializeField]
    private float peekDuration = 1f;

    private CoverPoint currentCover;

    private Vector3 currentCoverNavPosition;

    private float coverTimer;
    private bool isPeeking;

    public CoverPoint CurrentCover =>
        currentCover;

    public bool HasCover =>
        currentCover != null;

    public bool IsPeeking =>
        isPeeking;

    private void Awake()
    {

        enemyController =
            GetComponent<EnemyController>();

        if (navigation == null)
        {
            navigation =
                GetComponent<EnemyNavigationController>();
        }

        if (combat == null)
        {
            combat =
                GetComponent<EnemyCombatController>();
        }

        if (coverRegistry == null)
        {
            coverRegistry =
                FindFirstObjectByType<CoverRegistry>();
        }
    }

    public bool TryFindAndReserveCover()
    {
        if (coverRegistry == null)
            return false;

        if (combat == null ||
            !combat.HasTarget)
        {
            return false;
        }

        CoverPoint newCover =
            coverRegistry.FindBestCover(
                GetComponent<EnemyController>(),
                combat.Target
            );

        if (newCover == null)
            return false;

        ReleaseCover();

        if (!newCover.TryReserve(
            enemyController))
        {
            return false;
        }

        currentCover = newCover;

        return true;
    }

    public bool MoveToCurrentCover()
    {
        if (currentCover == null)
            return false;

        if (navigation == null)
            return false;

        bool success =
            navigation.MoveToValidated(
                currentCover.Position,
                0.1f,
                2f,
                out currentCoverNavPosition
            );

        if (!success)
        {
            ReleaseCover();
            return false;
        }

        return true;
    }

    public bool HasReachedCover()
    {
        if (currentCover == null)
            return false;

        if (navigation == null)
            return false;

        return navigation.HasReached(
            currentCoverNavPosition,
            coverArrivalDistance
        );
    }

    public void EnterCover()
    {
        if (navigation != null)
        {
            navigation.Stop();

            if (combat != null &&
                combat.HasTarget)
            {
                navigation.RotateTowards(
                    combat.Target.position
                );
            }
        }

        isPeeking = false;
        coverTimer = coverHideDuration;
    }

    public void UpdateCoverCombat()
    {
        if (currentCover == null)
            return;

        if (combat == null ||
            !combat.HasTarget)
        {
            return;
        }

        if (navigation != null)
        {
            navigation.RotateTowards(
                combat.Target.position
            );
        }

        if (isPeeking)
        {
            UpdatePeekCombat();
        }

        coverTimer -= Time.deltaTime;

        if (coverTimer > 0f)
            return;

        if (!isPeeking)
        {
            StartPeek();
        }
        else
        {
            ReturnToCover();
        }
    }

    private void UpdatePeekCombat()
    {
        if (currentCover == null ||
            currentCover.PeekPoint == null)
        {
            return;
        }

        if (navigation == null ||
            !navigation.IsReady)
        {
            return;
        }

        if (!navigation.HasReached(
                currentCover.PeekPoint.position,
                0.2f))
        {
            return;
        }

        navigation.Stop();

        if (combat == null ||
            !combat.HasTarget)
        {
            return;
        }

        navigation.RotateTowards(
            combat.Target.position
        );

        combat.TryFire();
    }

    private void StartPeek()
    {
        if (currentCover == null ||
            currentCover.PeekPoint == null)
        {
            return;
        }

        isPeeking = true;
        coverTimer = peekDuration;

        if (navigation == null)
            return;

        navigation.MoveTo(
            currentCover.PeekPoint.position,
            0.1f
        );
    }

    private void ReturnToCover()
    {
        if (currentCover == null)
            return;

        isPeeking = false;
        coverTimer = coverHideDuration;

        if (navigation == null)
            return;

        navigation.MoveTo(
            currentCover.Position,
            0.1f
        );
    }

    public void ReleaseCover()
    {
        if (currentCover == null)
            return;

        EnemyController controller =
            GetComponent<EnemyController>();

        currentCover.Release(
            enemyController
        );
        currentCover = null;

        isPeeking = false;
    }
}