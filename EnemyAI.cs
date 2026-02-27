using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Enemy AI controller featuring field-of-view detection, raycast line-of-sight checks,
/// last-known-position investigation, and a catch/kill state machine.
/// Supports two enemy variants: standard and wraith (360° rear detection).
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    #region Settings
    [Header("Movement")]
    [SerializeField] private float roamingSpeed = 3f;
    [SerializeField] private float chaseSpeed = 6f;

    [Header("Detection")]
    [SerializeField] private float fieldOfViewAngle = 80f;
    [SerializeField] private Transform raycastOrigin;

    [Header("Variant")]
    [SerializeField] private bool isWraithVariant = false;

    [Header("References")]
    [SerializeField] private Transform patrolTarget;
    [SerializeField] private Transform lastSeenMarker;
    [SerializeField] private Transform killTeleportPoint;
    [SerializeField] private MenuManager menuManager;

    [Header("Audio")]
    [SerializeField] private AudioSource footstepsAudio;

    [Header("Animators")]
    [SerializeField] private Animator enemyAnimator;
    [SerializeField] private Animator cameraAnimator;

    [Header("Cameras")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Camera deathCamera;
    #endregion

    #region State (readable by other systems)
    public bool CanSeePlayer { get; private set; }
    public bool IsChasing { get; private set; }
    public bool IsCatching { get; private set; }
    #endregion

    #region Trigger Zones (set by collider trigger scripts)
    [HideInInspector] public bool inChaseZone = false;
    [HideInInspector] public bool inCatchZone = false;
    [HideInInspector] public bool isDoorBlocking = false;
    [HideInInspector] public Transform doorWaitPosition;
    #endregion

    // Component references
    private NavMeshAgent agent;
    private LookBehind lookBehindScript;

    // Cached player references
    private Transform playerTransform;
    private Hiiden_NotHidden playerHiddenState;
    private Character_movement playerMovement;

    #region Unity Lifecycle
    private void Start()
    {
        InitializeComponents();
        deathCamera.enabled = false;
    }

    private void Update()
    {
        if (isDoorBlocking && doorWaitPosition != null)
        {
            agent.SetDestination(doorWaitPosition.position);
            return;
        }

        UpdatePerception();
        UpdateStateMachine();
    }
    #endregion

    #region Initialization
    private void InitializeComponents()
    {
        agent = GetComponent<NavMeshAgent>();

        if (isWraithVariant)
        {
            lookBehindScript = GetComponent<LookBehind>();
        }

        // Cache player components to avoid repeated GetComponent calls
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            playerHiddenState = player.GetComponent<Hiiden_NotHidden>();
            playerMovement = player.GetComponent<Character_movement>();
        }
        else
        {
            Debug.LogError($"EnemyAI on {gameObject.name}: No Player tag found in scene.");
        }
    }
    #endregion

    #region Perception
    private void UpdatePerception()
    {
        bool withinFOV = IsPlayerWithinFOV();
        bool playerHidden = playerHiddenState != null && playerHiddenState.hidden;

        if (withinFOV && !playerHidden)
        {
            CanSeePlayer = HasLineOfSight();
        }
        else
        {
            CanSeePlayer = false;

            // Restore player movement freedom when enemy loses sight
            if (!IsChasing && playerMovement != null)
            {
                playerMovement.cantMove = false;
            }
        }
    }

    private bool IsPlayerWithinFOV()
    {
        if (playerTransform == null) return false;

        Vector3 directionToPlayer = playerTransform.position - transform.position;
        float angle = Vector3.Angle(directionToPlayer, transform.forward);

        if (isWraithVariant && lookBehindScript != null && lookBehindScript.lookingBehind)
        {
            return true; // Wraith detects all angles when looking behind
        }

        return angle <= fieldOfViewAngle;
    }

    private bool HasLineOfSight()
    {
        if (raycastOrigin == null || playerTransform == null) return false;

        Vector3 direction = playerTransform.position - raycastOrigin.position;
        Debug.DrawRay(raycastOrigin.position, direction, Color.green);

        if (Physics.Raycast(raycastOrigin.position, direction, out RaycastHit hit))
        {
            return hit.collider.CompareTag("Player");
        }

        return false;
    }
    #endregion

    #region State Machine
    private void UpdateStateMachine()
    {
        if (inCatchZone && !IsPlayerHidden())
        {
            EnterCatchState();
            return;
        }

        if (CanSeePlayer)
        {
            EnterChaseState();
        }
        else if (IsChasing)
        {
            InvestigateLastKnownPosition();
        }
        else
        {
            Patrol();
        }
    }

    private void EnterChaseState()
    {
        IsChasing = true;

        // Update last known position continuously while visible
        lastSeenMarker.position = playerTransform.position;
        agent.SetDestination(lastSeenMarker.position);

        SetSpeed(chaseSpeed);
        FaceMovementDirection();

        enemyAnimator.SetBool("Chase", true);

        if (playerMovement != null)
        {
            playerMovement.cantHide = true;
        }
    }

    private void InvestigateLastKnownPosition()
    {
        agent.SetDestination(lastSeenMarker.position);
        SetSpeed(chaseSpeed);
        FaceMovementDirection();
        enemyAnimator.SetBool("Chase", true);

        // Check if investigation is complete (reached last known position)
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            ExitChaseState();
        }
    }

    private void ExitChaseState()
    {
        IsChasing = false;
        enemyAnimator.SetBool("Chase", false);

        if (playerMovement != null)
        {
            playerMovement.cantHide = false;
        }
    }

    private void Patrol()
    {
        if (patrolTarget == null) return;

        agent.SetDestination(patrolTarget.position);
        SetSpeed(roamingSpeed);
        FaceMovementDirection();

        cameraAnimator.SetBool("DieBool", false);
        enemyAnimator.SetBool("Catch", false);
    }

    private void EnterCatchState()
    {
        if (IsCatching) return;
        IsCatching = true;

        // Wraith stays in place; standard enemy teleports behind the player
        if (!isWraithVariant && killTeleportPoint != null)
        {
            transform.position = killTeleportPoint.position;
        }

        agent.isStopped = true;

        deathCamera.enabled = true;
        cameraAnimator.SetBool("DieBool", true);

        enemyAnimator.SetBool("Chase", false);
        enemyAnimator.SetBool("Catch", true);

        if (playerMovement != null)
        {
            playerMovement.cantMove = true;
            playerMovement.cantHide = false;
        }
    }
    #endregion

    #region Helpers
    private bool IsPlayerHidden()
    {
        return playerHiddenState != null && playerHiddenState.hidden;
    }

    private void SetSpeed(float speed)
    {
        if (Mathf.Approximately(agent.speed, speed)) return;

        agent.speed = speed;

        if (speed >= chaseSpeed && footstepsAudio != null && !footstepsAudio.isPlaying)
            footstepsAudio.Play();
        else if (speed < chaseSpeed && footstepsAudio != null && footstepsAudio.isPlaying)
            footstepsAudio.Stop();
    }

    private void FaceMovementDirection()
    {
        agent.updateRotation = false;
        transform.LookAt(agent.steeringTarget);
    }

    public void StopMovement() => agent.speed = 0f;
    public void ResumeMovement() => agent.speed = IsChasing ? chaseSpeed : roamingSpeed;
    #endregion

    #region Debug Visualization
    private void OnDrawGizmosSelected()
    {
        // Draw FOV cone
        Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
        Vector3 leftBound = Quaternion.Euler(0, -fieldOfViewAngle, 0) * transform.forward * 8f;
        Vector3 rightBound = Quaternion.Euler(0, fieldOfViewAngle, 0) * transform.forward * 8f;
        Gizmos.DrawRay(transform.position, leftBound);
        Gizmos.DrawRay(transform.position, rightBound);

        // Draw line to last known position
        if (lastSeenMarker != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, lastSeenMarker.position);
            Gizmos.DrawWireSphere(lastSeenMarker.position, 0.3f);
        }
    }
    #endregion
}