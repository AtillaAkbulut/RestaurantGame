//ENEMY CONTROLLER

using UnityEngine;

public enum EnemyState
{
    Entering,
    Chasing,

    MovingToCover,
    InCover,

    Holding,

    Combat,
    Dead
}

public class EnemyController : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private HealthComponent health;
    [SerializeField] private EnemyNavigationController navigation;
    [SerializeField] private EnemyCombatController combat;
    [SerializeField] private EnemyCoverController cover;
    [SerializeField] private EnemyCorpseController corpseController;

    [Header("Group Combat")]
    [SerializeField]
    private EnemyCombatRole combatRole = EnemyCombatRole.Advance;

    [Header("Hold Behaviour")]
    [SerializeField] private float holdMaxDistance = 8f;
    [SerializeField] private float holdStoppingDistance = 5f;

    [SerializeField] private EnemyState currentState;

    public EnemyState CurrentState => currentState;
    public EnemyCombatRole CombatRole => combatRole;

    public Transform Target =>
        combat != null
            ? combat.Target
            : null;


    private void Awake()
    {

        if (corpseController == null)
        {
            corpseController =
                GetComponent<EnemyCorpseController>();
        }

        if (cover == null)
        {
            cover =
                GetComponent<EnemyCoverController>();
        }

        if (combat == null)
        {
            combat =
                GetComponent<EnemyCombatController>();
        }

        if (navigation == null)
        {
            navigation =
                GetComponent<EnemyNavigationController>();
        }
        
        if (health == null)
            health = GetComponent<HealthComponent>();   

    }

    private void Start()
    {
        if (combat == null)
            return;

        if (!combat.FindPlayer())
            return;

        StartBehaviourForCurrentRole();
    }

    private void StartBehaviourForCurrentRole()
    {
        

        if (currentState == EnemyState.Dead)
            return;

        switch (combatRole)
        {
            case EnemyCombatRole.Cover:
                
                TryEnterCoverBehaviour();
                break;

            case EnemyCombatRole.Hold:
                EnterHolding();
                break;

            case EnemyCombatRole.Advance:
            default:
                
                EnterChasing();
                break;
        }
    }



    public void SetCombatRole(
    EnemyCombatRole role)
    {
        combatRole = role;

        if (currentState ==
            EnemyState.Dead)
        {
            return;
        }

        if (combat == null ||
            !combat.HasTarget)
        {
            return;
        }

        switch (combatRole)
        {
            case EnemyCombatRole.Cover:
                TryEnterCoverBehaviour();
                break;

            case EnemyCombatRole.Hold:
                cover?.ReleaseCover();
                EnterHolding();
                break;

            case EnemyCombatRole.Advance:
            default:
                cover?.ReleaseCover();
                EnterChasing();
                break;
        }
    }

    private void TryEnterCoverBehaviour()
    {
        if (cover == null)
        {
            EnterChasing();
            return;
        }

        if (!cover.TryFindAndReserveCover())
        {
            EnterChasing();
            return;
        }

        EnterMovingToCover();
    }

    private void EnterMovingToCover()
    {
        currentState =
            EnemyState.MovingToCover;

        if (cover == null ||
            !cover.MoveToCurrentCover())
        {
            EnterChasing();
        }
    }

    private void OnEnable()
    {
        if (health != null)
            health.Died += HandleDeath;
    }

    private void OnDisable()
    {
        if (health != null)
            health.Died -= HandleDeath;
    }


    private void Update()
    {
        if (currentState ==
            EnemyState.Dead)
        {
            return;
        }

        if (combat == null ||
            !combat.HasTarget)
        {
            return;
        }

        switch (currentState)
        {
            case EnemyState.Chasing:
                UpdateChasing();
                break;

            case EnemyState.MovingToCover:
                UpdateMovingToCover();
                break;

            case EnemyState.InCover:
                UpdateInCover();
                break;

            case EnemyState.Holding:
                UpdateHolding();
                break;

            case EnemyState.Combat:
                UpdateCombat();
                break;
        }
    }

    private void EnterChasing()
    {
        currentState =
            EnemyState.Chasing;
    }

    private void EnterHolding()
    {
        currentState =
            EnemyState.Holding;

        navigation?.Stop();
    }

    private void UpdateHolding()
    {
        if (combat == null ||
            !combat.HasTarget)
        {
            return;
        }

        if (navigation == null ||
            !navigation.IsReady)
        {
            return;
        }

        float distance =
            combat.GetDistanceToTarget();

        if (distance > holdMaxDistance)
        {
            navigation.MoveTo(
                combat.Target.position,
                holdStoppingDistance
            );

            navigation.RotateTowardsMovement();

            return;
        }

        navigation.Stop();

        navigation.RotateTowards(
            combat.Target.position
        );

        combat.TryFire();
    }

    private void UpdateChasing()
    {
        if (navigation == null ||
            !navigation.IsReady)
        {
            return;
        }

        if (combat == null ||
            !combat.HasTarget)
        {
            return;
        }

        if (combat.IsWithinPreferredRange())
        {
            EnterCombat();
            return;
        }

        navigation.MoveToDefault(
            combat.Target.position
        );

        navigation.RotateTowardsMovement();
    }

    private void EnterCombat()
    {
        currentState =
            EnemyState.Combat;

        navigation?.Stop();
    }

    private void UpdateMovingToCover()
    {
        if (cover == null ||
            !cover.HasCover)
        {
            EnterChasing();
            return;
        }

        navigation?.RotateTowardsMovement();

        if (!cover.HasReachedCover())
            return;

        EnterCover();
    }

    private void EnterCover()
    {
        currentState =
            EnemyState.InCover;

        cover?.EnterCover();
    }

    private void UpdateInCover()
    {
        if (cover == null ||
            !cover.HasCover)
        {
            EnterChasing();
            return;
        }

        cover.UpdateCoverCombat();
    }

    private void UpdateCombat()
    {
        if (combat == null ||
            !combat.HasTarget)
        {
            return;
        }

        float distance =
            combat.GetDistanceToTarget();

        if (distance >
            combat.PreferredCombatRange + 0.5f)
        {
            EnterChasing();
            return;
        }

        navigation?.RotateTowards(
            combat.Target.position
        );

        if (!combat.HasLineOfSight())
        {
            EnterChasing();
            return;
        }

        combat.FireAtTarget();
    }

    private void HandleDeath()
    {
        currentState =
            EnemyState.Dead;

        cover?.ReleaseCover();

        combat?.DisableWeapon();

        navigation?.DisableAgent();

        corpseController?.ActivateCorpse();

        enabled = false;
    }
}