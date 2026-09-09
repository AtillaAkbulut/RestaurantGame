using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDodgeController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody playerRigidbody;
    [SerializeField] private Animator animator;

    // Dodge sýrasýnda normal movement scriptini kapatacaðýz.
    [SerializeField] private Behaviour movementBehaviour;

    [Header("Dodge")]
    [SerializeField] private float dodgeDistance = 2.5f;
    [SerializeField] private float dodgeDuration = 0.6f;
    [SerializeField] private float dodgeCooldown = 2f;

    [Header("Input Buffer")]
    [SerializeField] private float inputBufferDuration = 0.15f;

    private static readonly int JumpHash =
        Animator.StringToHash("Jump");

    private bool isDodging;

    private float nextDodgeTime;
    private float bufferedInputUntil;

    private bool hasBufferedInput;
    public bool IsDodging => isDodging;

    private void Awake()
    {
        if (playerRigidbody == null)
        {
            playerRigidbody =
                GetComponent<Rigidbody>();
        }
    }

    private void Update()
    {
        if (isDodging)
            return;

        if (!hasBufferedInput)
            return;

        if (Time.time >
            bufferedInputUntil)
        {
            hasBufferedInput = false;
            return;
        }

        if (Time.time <
            nextDodgeTime)
        {
            return;
        }

        hasBufferedInput = false;

        StartCoroutine(
            DodgeRoutine()
        );
    }

    public void OnDodge(InputValue value)
    {
        if (!value.isPressed)
            return;

        hasBufferedInput = true;

        bufferedInputUntil =
            Time.time +
            inputBufferDuration;
    }

    private IEnumerator DodgeRoutine()
    {
        if (isDodging)
            yield break;

        if (playerRigidbody == null)
            yield break;

        isDodging = true;

        nextDodgeTime =
            Time.time +
            dodgeCooldown;

        if (movementBehaviour != null)
        {
            movementBehaviour.enabled =
                false;
        }

        Vector3 dodgeDirection =
            transform.forward;

        dodgeDirection.y = 0f;

        if (dodgeDirection.sqrMagnitude <
            0.001f)
        {
            dodgeDirection =
                Vector3.forward;
        }

        dodgeDirection.Normalize();

        if (animator != null)
        {
            animator.SetTrigger(
                JumpHash
            );
        }

        Vector3 startPosition =
            playerRigidbody.position;

        Vector3 targetPosition =
            startPosition +
            dodgeDirection *
            dodgeDistance;

        float elapsed = 0f;

        while (elapsed <
               dodgeDuration)
        {
            elapsed +=
                Time.fixedDeltaTime;

            float t =
                Mathf.Clamp01(
                    elapsed /
                    dodgeDuration
                );

            // Baþlangýç ve bitiþi biraz
            // yumuþatýr.
            t = Mathf.SmoothStep(
                0f,
                1f,
                t
            );

            Vector3 position =
                Vector3.Lerp(
                    startPosition,
                    targetPosition,
                    t
                );

            playerRigidbody.MovePosition(
                position
            );

            yield return
                new WaitForFixedUpdate();
        }

        playerRigidbody.MovePosition(
            targetPosition
        );

        isDodging = false;

        if (movementBehaviour != null)
        {
            movementBehaviour.enabled =
                true;
        }
    }
}