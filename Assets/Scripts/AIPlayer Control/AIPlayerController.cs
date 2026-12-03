using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIPlayerController : MonoBehaviour
{
    public Transform playerTransform; // Reference to the player's transform
    private Animator animator; // Animator component for controlling animations
    private NavMeshAgent agent; // NavMeshAgent component for pathfinding
    private Rigidbody rb;

    private float originalSpeed; // Agent speed

    public Transform launchPointTransform; // Point from which the boomerang is launched
    public GameObject boomerang; // Boomerang prefab
    public float launchVelocity = 40f; // Velocity at which the boomerang is launched

    private Vector3 playerBoomerangLaunchPoint; // Launch point of the player's boomerang
    private Vector3 playerBoomerangDirection; // Direction of the player's boomerang
    private float boomerangFlyDuration; // Duration the boomerang will fly

    private float maxAttackRange; // Maximum range for attacking with the boomerang
    private bool isAttacking = false;
    private float randomAttackRange;
    private float randomAttackInterval;

    // Idle timer and limitation
    private float napTimer = 0f;
    private const float MAX_NAP_TIME = 10f;
    public Collider notAllowedNapArea;

    // Chase timer and limitation
    private float chaseTimer = 0f;
    private const float MAX_CHASE_TIME = 20f;
    private float chasingThreshold = 5f;

    // private float jumpClipDuration; // Duration of the jump animation
    // private float jumpForce = 4f;
    private float jumpDuration;

    private bool isTransfering;
    private OffMeshLinkData jumpData;

    private bool isAIInDanger = false; // Check if AI is in danger
    private float lastAttackTime; // Time when the last attack occurred
    
    private const float EVASION_DISTANCE = 5f; // Distance to evade when in danger

    private bool isEventRegistered = false;  // Check if event is registered

    // private bool isGameOver = false;

    // State machine
    public enum State { Nap, Chase, Attack, Evade }
    private State currentState;

    void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        originalSpeed = agent.speed;

        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        jumpDuration = CalculateAnimationDuration("JumpWhileRunning");

        // Initialize lastAttackTime to allow first attack
        lastAttackTime = Time.time;

        currentState = (Random.Range(0, 2) == 0) ? State.Nap : State.Chase;
    }

    // Register event listener for player's boomerang firing event
    private void OnEnable()
    {
        if (!isEventRegistered)
        {
            PlayerController.OnBoomerangFired += OnPlayerBoomerangFired;
            isEventRegistered = true;
        }
    }

    // Unregister event listener when disabled
    private void OnDisable()
    {
        if (isEventRegistered)
        {
            PlayerController.OnBoomerangFired -= OnPlayerBoomerangFired;
            isEventRegistered = false;
        }
    }

    void Update()
    {
        if (playerTransform == null)
        {
            return;  
        }
        
        // Calculate flight duration and max attack range based on launch height and gravity
        float relativeLaunchHeight = launchPointTransform.position.y - transform.position.y;
        boomerangFlyDuration = Mathf.Sqrt(2 * relativeLaunchHeight / Mathf.Abs(Physics.gravity.y));
        maxAttackRange = boomerangFlyDuration  * launchVelocity;
        // Debug.Log(boomerangFlyDuration);

        // Switch to attack state if within range
        if (Vector3.Distance(transform.position, playerTransform.position) < maxAttackRange)
        {
            currentState = State.Attack;
        }

        // Handle jump animation synchronization with jump behavior
        if (agent.isOnOffMeshLink)
        {
            StartCoroutine(HandleJump());
        }

        if (currentState == State.Nap && notAllowedNapArea.bounds.Contains(transform.position))
        {
            currentState = State.Chase;
        }

        AvoidMovingObstacle();
        CheckForwardObstacle();

        // Update animation
        Vector3 localVelocity = transform.InverseTransformDirection(agent.velocity);
        float speed = localVelocity.magnitude / agent.speed;

        animator.SetFloat("Horizontal", localVelocity.x);
        animator.SetFloat("Vertical", localVelocity.z);
        animator.SetFloat("Speed", speed);

        animator.SetBool("IsNapping", currentState == State.Nap);

        switch (currentState)
        {
            case State.Nap:
                agent.isStopped = true;
                DoNap();
                break;
            case State.Chase:
                agent.isStopped = false;
                DoChase();
                break;
            case State.Attack:
                agent.isStopped = false;
                DoAttack();
                break;
            case State.Evade:
                agent.isStopped = false;
                DoEvade();
                break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == notAllowedNapArea && currentState == State.Nap)
        {
            currentState = State.Chase;
        }
    }

    private void DoNap()
    {
        if (notAllowedNapArea.bounds.Contains(transform.position))
        {
            agent.isStopped = false;
            currentState = State.Chase;
            return;
        }

        napTimer += Time.deltaTime;
        if (napTimer >= MAX_NAP_TIME)
        {
            napTimer = 0f;
            
            agent.isStopped = false;
            currentState = State.Chase;
        }
    }

    private void DoChase()
    {
        if (playerTransform == null) return;

        Vector3 directionToPlayer = (playerTransform.position - transform.position).normalized;

        bool playerVisible = false;

        for (float yOffset = 0f; yOffset <= 7f; yOffset += 1f)
        {
            Vector3 rayOrigin = transform.position + Vector3.up * yOffset;
            if (Physics.Raycast(rayOrigin, directionToPlayer, out RaycastHit hit, Mathf.Infinity) && hit.transform == playerTransform)
            {
                playerVisible = true;
                break;
            }
        }

        Vector3 targetPosition;
        if (playerVisible)
        {
            targetPosition = playerTransform.position - directionToPlayer * chasingThreshold;
        }
        else
        {
            float randomDistance = Random.Range(2f, 15f);
            targetPosition = transform.position + directionToPlayer * randomDistance;
        }

        NavMeshHit navHit;
        if (NavMesh.SamplePosition(targetPosition, out navHit, 3f, NavMesh.AllAreas))
        {
            agent.SetDestination(navHit.position);

            Vector3 directionToTarget = navHit.position - transform.position;
            if (directionToTarget != Vector3.zero)
            { 
                directionToTarget.y = 0;
                Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, agent.angularSpeed * Time.deltaTime);
            }
        }

        chaseTimer += Time.deltaTime;
        if (chaseTimer > MAX_CHASE_TIME)
        {
            chaseTimer = 0f;
            currentState = (Random.Range(0, 2) == 0) ? State.Nap : State.Chase;
        }
    }

    private IEnumerator HandleJump()
    {
        if (!isTransfering)
        {
            animator.SetTrigger("Jump");
            jumpData = agent.currentOffMeshLinkData;
            isTransfering = true;

            jumpDuration = jumpDuration / jumpDuration * 1.35f;
            animator.SetFloat("JumpSpeed", jumpDuration);
        }

        float elapsedTime = 0f;
        Vector3 startPos = jumpData.startPos;
        Vector3 endPos = jumpData.endPos;
        
        while (elapsedTime < jumpDuration)
        {
            float t = elapsedTime / jumpDuration;
            Vector3 posLerp = Vector3.Lerp(startPos, endPos, t);
            posLerp.y += 2f * Mathf.Sin(Mathf.PI * t);
            agent.transform.position = posLerp;
            agent.nextPosition = posLerp;

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        agent.transform.position = endPos;
        agent.nextPosition = endPos;

        animator.ResetTrigger("Jump");
        animator.SetFloat("JumpSpeed", 1f);
        isTransfering = false;
        agent.CompleteOffMeshLink();
    }

    private void DoAttack()
    {
        if (playerTransform == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        
        if (distanceToPlayer <= maxAttackRange)
        {
            Vector3 directionToPlayer = playerTransform.position - transform.position;
            if (directionToPlayer != Vector3.zero)
            {
                directionToPlayer.y = 0; 
                Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, agent.angularSpeed * Time.deltaTime);
            }

            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                Vector3 randomDirection = Random.insideUnitSphere;
                randomDirection.y = 0; 
                randomDirection.Normalize();
                float randomDistance = Random.Range(chasingThreshold, maxAttackRange / 2);
                Vector3 targetPosition = transform.position + randomDirection * randomDistance;

                NavMeshHit hit;
                if (NavMesh.SamplePosition(targetPosition, out hit, 3f, NavMesh.AllAreas))
                {
                    agent.SetDestination(hit.position);
                }
            }

            float timeSinceLastAttack = Time.time - lastAttackTime;

            randomAttackRange = Random.value > 0.5f ? maxAttackRange / 2f : maxAttackRange;
            randomAttackInterval = randomAttackRange == maxAttackRange ? 
            Random.Range(3f, boomerangFlyDuration * 10f) : 
            Random.Range(boomerangFlyDuration * 10f, 10f);

            if (distanceToPlayer <= randomAttackRange &&
                timeSinceLastAttack >= randomAttackInterval &&
                !isAttacking)
            {
                animator.ResetTrigger("Attack");

                StartCoroutine(PerformAttack());
            }
        }
        else
        {
            currentState = State.Chase;
        }
    }

    private IEnumerator PerformAttack()
    {
        isAttacking = true;
        animator.SetTrigger("Attack");

        LaunchBoomerang();

        yield return new WaitForSeconds(0.1f);

        randomAttackRange = Random.value > 0.5f ? maxAttackRange / 2f : maxAttackRange;
        randomAttackInterval = randomAttackRange == maxAttackRange ? 
            Random.Range(3f, boomerangFlyDuration * 10f) : 
            Random.Range(boomerangFlyDuration * 10f, 10f);

        lastAttackTime = Time.time;
        isAttacking = false;
    }

    public void LaunchBoomerang()
    {
        if (playerTransform == null) return;

        if (isAttacking)
        {
            Vector3 targetPosition = new Vector3(
                playerTransform.position.x,
                launchPointTransform.position.y,
                playerTransform.position.z
            );

            float angle = Random.Range(-45f, 45f);
            Vector3 directionToPlayer = (targetPosition - launchPointTransform.position).normalized;
            Vector3 offsetDirection = Quaternion.Euler(0, angle, 0) * directionToPlayer;

            float offsetDistance = Random.Range(1f, 5f);
            Vector3 offsetTargetPosition = targetPosition + offsetDirection * offsetDistance;

            Vector3 finalDirection = (offsetTargetPosition - launchPointTransform.position).normalized;
            var boomerangInstance = Instantiate(boomerang, launchPointTransform.position, Quaternion.LookRotation(-transform.up));
            boomerangInstance.GetComponent<Rigidbody>().velocity = finalDirection * launchVelocity;

            lastAttackTime = Time.time;
            isAttacking = false;
        }
    }

    private void DoEvade()
    {
        Vector3 boomerangEndPoint = playerBoomerangLaunchPoint + playerBoomerangDirection * maxAttackRange;

        if (IsAIInDanger(transform.position, playerBoomerangLaunchPoint, boomerangEndPoint))
        {
            animator.SetTrigger("Evade");

            Vector3 evadeDirection = (transform.position - playerBoomerangLaunchPoint).normalized;

            // Set a target position for evasion
            Vector3 evadeTarget = transform.position + evadeDirection * EVASION_DISTANCE;
            agent.speed = originalSpeed * 2;
            agent.SetDestination(evadeTarget);

            // Check if the AI has reached close to the evade destination
            if (Vector3.Distance(transform.position, evadeTarget) < 0.1f)
            {
                agent.speed = originalSpeed;
                isAIInDanger = false;
                currentState =  (Random.Range(0, 2) == 0) ? State.Attack : State.Chase;
            }
        }
        else
        {
            // If not in danger, decide to nap or chase
            currentState =  (Random.Range(0, 2) == 0) ? State.Attack : State.Chase;
        }
    }

    private bool IsAIInDanger(Vector3 aiPosition, Vector3 boomerangStart, Vector3 boomerangEnd)
    {
        Vector3 line = boomerangEnd - boomerangStart;
        float lineLengthSquared = line.sqrMagnitude;

        float t = Mathf.Clamp01(Vector3.Dot(aiPosition - boomerangStart, line) / lineLengthSquared);
        Vector3 projection = boomerangStart + t * line;  
        float distanceToPlayerBoomerangTrajectory = Vector3.Distance(aiPosition, projection);

        isAIInDanger = distanceToPlayerBoomerangTrajectory <= EVASION_DISTANCE;

        return isAIInDanger;
    }

    private void OnPlayerBoomerangFired(Vector3 playerBoomerangLaunchPoint)
    {
        // The height of player's launch point should be same as the height of AI player's launch point
        this.playerBoomerangLaunchPoint = playerBoomerangLaunchPoint;
        playerBoomerangDirection = playerBoomerangLaunchPoint.normalized;

        currentState = State.Evade;
    }

    private void AvoidMovingObstacle() 
    {
        float detectionRadius = 10f;
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, detectionRadius);

        foreach (var collider in hitColliders)
        {
            if (collider.CompareTag("MovingBlock"))
            {
                Rigidbody rb = collider.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    Vector3 obstacleVelocity = rb.velocity;
                    Vector3 futurePosition = collider.transform.position + obstacleVelocity * 1f; 

                    Vector3 evadeDirection = (transform.position - futurePosition).normalized;
                    Vector3 evadeTarget = transform.position + evadeDirection * EVASION_DISTANCE;

                    NavMeshHit navHit;
                    if (NavMesh.SamplePosition(evadeTarget, out navHit, 3f, NavMesh.AllAreas))
                    {
                        agent.speed = originalSpeed * 2f;
                        agent.SetDestination(navHit.position);
                        StartCoroutine(ResumeChaseAfterEvade(navHit.position));
                        return;
                    }
                }
            }
        }
    }

    private IEnumerator ResumeChaseAfterEvade(Vector3 evadeTarget)
    {
        if (playerTransform == null) yield return null;

        while (Vector3.Distance(transform.position, evadeTarget) > 0.8f)
        {
            agent.speed = originalSpeed;
            yield return null; 
        }

        Vector3 directionToPlayer = (playerTransform.position - transform.position).normalized;

        if (Physics.Raycast(transform.position, directionToPlayer, out RaycastHit hit) && hit.transform.CompareTag("MovingBlock"))
        { 
            currentState = State.Chase;
        }   
    }

    private void CheckForwardObstacle()
    {
        float obstacleDetectionDistance = Random.Range(0f, 3f);
        Vector3 forward = transform.forward;
        
        if (Physics.Raycast(transform.position, forward, out RaycastHit hit, obstacleDetectionDistance))
        {
            if (hit.collider != null)
            {
                DoChase();
            }
        }
    }

    private float CalculateAnimationDuration(string targetClip)
    {
        float totalDuration = 0f;
        AnimationClip[] clips = animator.runtimeAnimatorController.animationClips;

        foreach (AnimationClip clip in clips)
        {
            if (clip.name == targetClip)
            {
                totalDuration += clip.length;
            }
        }

        return totalDuration;
    }
}