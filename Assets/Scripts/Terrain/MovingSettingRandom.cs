using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingSettingRandom : MonoBehaviour
{
    public Vector3 movementAxis; // default moving axis
    private float moveSpeed;
    public int moveDirection;
    private PlayerTrappedDetector playerTrappedDetector;

    public float minSpeed = 1f; 
    public float maxSpeed = 5f; 
    public float movementRange = 23f; // allowed range
    public float blockDetectionRadius = 5.0f; // collision detection radius for two blocks
    public float wallDetectionDistance = 1.0f;
    public float collisionCooldown = 1.0f; 


    private Vector3 startPosition;
    private Rigidbody rb;
    private float lastReverseTime;


    void Start()
    {

        startPosition = transform.position;
        moveSpeed = Random.Range(minSpeed, maxSpeed);
        moveDirection =  1;
        rb = GetComponent<Rigidbody>();

        // get player obj and playerTrappedDetector
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTrappedDetector = player.GetComponent<PlayerTrappedDetector>();
        }
    }

    void FixedUpdate()
    {
        if (Time.time - lastReverseTime > collisionCooldown && ShouldReverseDirection())
        {
            ReverseDirection();
        }
        else
        {
            MoveBlock();
        }
    }

    bool ShouldReverseDirection()
    {
        float currentDistance = Vector3.Distance(startPosition, transform.position);
        if (currentDistance > movementRange) return true;
        if (IsAnotherBlockNearby()) return true;
        if (IsWallNearby()) return true;
        if (playerTrappedDetector != null && playerTrappedDetector.isTrapped) return true;

        return false;
    }

    bool IsWallNearby()
    {
        // check if a `Wall` on the current moving direction is close 
        RaycastHit hit;
        Vector3 direction = movementAxis * moveDirection;
        if (Physics.Raycast(transform.position, direction, out hit, wallDetectionDistance))
        {
            return hit.collider.CompareTag("Wall");
        }
        return false;
    }

    bool IsAnotherBlockNearby()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, blockDetectionRadius);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.gameObject.CompareTag("MovingBlock") && hitCollider.gameObject != gameObject)
            {
                return true;
            }
        }
        return false;
    }


    void MoveBlock()
    {
        float movement = moveSpeed * moveDirection * Time.deltaTime;
        Vector3 newPosition = transform.position + movementAxis * movement;

        rb.MovePosition(newPosition); // move Rigidbody 
    }



    void ReverseDirection()
    {
        moveDirection *= -1;
        moveSpeed = Random.Range(minSpeed, maxSpeed);
        lastReverseTime = Time.time;
    }

    void OnDrawGizmosSelected()
    {
        // visualize the collision detection range
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + movementAxis * moveDirection * wallDetectionDistance);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, blockDetectionRadius);
    }
}