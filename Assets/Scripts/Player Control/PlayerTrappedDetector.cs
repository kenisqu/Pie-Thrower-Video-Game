using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerTrappedDetector : MonoBehaviour
{
    public bool isTrapped { get; private set; }
    private bool isTouchingWall = false;
    private bool isTouchingBlock = false;
    private Vector3 blockDirection; 
    private GameObject movingBlock; 


    void Start()
    {
        isTrapped = false;
    }

    void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.CompareTag("Wall"))
        {
            isTouchingWall = true;
            Debug.Log("Player is touching Wall");
            CheckForTrap();
        }


        if (collision.gameObject.CompareTag("MovingBlock"))
        {
            isTouchingBlock = true;
            movingBlock = collision.gameObject;
            blockDirection = movingBlock.GetComponent<MovingSettingRandom>().movementAxis * movingBlock.GetComponent<MovingSettingRandom>().moveDirection;
            Debug.Log("Player is touching MovingBlock");
            CheckForTrap();
        }
    }

    void OnCollisionExit(Collision collision)
    {

        if (collision.gameObject.CompareTag("Wall"))
        {
            isTouchingWall = false;
            isTrapped = false;
        }


        if (collision.gameObject.CompareTag("MovingBlock"))
        {
            isTouchingBlock = false;
            movingBlock = null;
            isTrapped = false;
        }
    }

    void CheckForTrap()
    {

        if (isTouchingWall && isTouchingBlock)
        {
            isTrapped = true;
            Debug.Log("Player is trapped!");
        }
    }

    bool IsPlayerInBlockDirection()
    {
        if (movingBlock == null) return false;

        Vector3 toPlayer = transform.position - movingBlock.transform.position;
        return Vector3.Dot(toPlayer.normalized, blockDirection.normalized) > 0.9f; 
    }

}