using System.Collections;
using UnityEngine;

public class PlaySoundOnMovingWallCollision : MonoBehaviour
{
    public float detectionDistance = 6f;  // the distance to trigger sound
    public float playDuration = 2f;      
    public float soundCooldown = 2f;  
    public float movementThreshold = 0.1f; // movingSound's speed threshod

    public AudioSource collisionAudioSource;  // sound for collision
    public AudioSource movingAudioSource;     // sound for moving

    private Rigidbody rb;  
    private Vector3 movementAxis;
    private bool soundOnCooldown = false; 

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        DetectMovementAxis();  // detect moving direction
        DetectProximity();     // detect distance to Wall and play collision sound
        PlayMovingSound();     // play moving sound
    }

    // play moving sound, when speed is larger than the threshod defined before
    void PlayMovingSound()
    {
        float speed = rb.velocity.magnitude;

        if (speed > movementThreshold)
        {
            if (!movingAudioSource.isPlaying)
            {
                movingAudioSource.Play(); 
            }
        }
        else
        {
            if (movingAudioSource.isPlaying)
            {
                movingAudioSource.Stop(); 
            }
        }
    }


    void DetectMovementAxis()
    {
        Vector3 velocity = rb.velocity;

        if (Mathf.Abs(velocity.x) > Mathf.Abs(velocity.z))
        {
            movementAxis = Vector3.right;  // if speed on x > speed on z, ==> x
        }
        else
        {
            movementAxis = Vector3.forward;  
        }
    }

    void DetectProximity()
    {
        if (movementAxis == Vector3.right || movementAxis == Vector3.left)
        {
            DetectLeftAndRight();  // if move along X axis, then check the wall on the left and right side of the moving block
        }
        else if (movementAxis == Vector3.forward || movementAxis == Vector3.back)
        {
            DetectFrontAndBack();  // if move along Z axis, then check the wall on the front and back side of the moving block
        }
    }

    void DetectLeftAndRight()
    {
        RaycastHit hitRight;
        if (Physics.Raycast(transform.position, Vector3.right, out hitRight, detectionDistance))
        {
            if (hitRight.collider.CompareTag("Wall"))
            {
                //Debug.Log("Detected wall in right: " + hitRight.collider.gameObject.name);
                PlaySoundWithCooldown();
            }
        }

        RaycastHit hitLeft;
        if (Physics.Raycast(transform.position, Vector3.left, out hitLeft, detectionDistance))
        {
            if (hitLeft.collider.CompareTag("Wall"))
            {
                //Debug.Log("Detected wall in left: " + hitLeft.collider.gameObject.name);
                PlaySoundWithCooldown();
            }
        }
    }

    void DetectFrontAndBack()
    {
        RaycastHit hitFront;
        if (Physics.Raycast(transform.position, Vector3.forward, out hitFront, detectionDistance))
        {
            if (hitFront.collider.CompareTag("Wall"))
            {
                //Debug.Log("Detected wall in front: " + hitFront.collider.gameObject.name);
                PlaySoundWithCooldown();
            }
        }

        RaycastHit hitBack;
        if (Physics.Raycast(transform.position, Vector3.back, out hitBack, detectionDistance))
        {
            if (hitBack.collider.CompareTag("Wall"))
            {
                //Debug.Log("Detected wall in back: " + hitBack.collider.gameObject.name);
                PlaySoundWithCooldown();
            }
        }
    }

    void PlaySoundWithCooldown()
    {
        if (!soundOnCooldown && !collisionAudioSource.isPlaying)
        {
            collisionAudioSource.Play();
            StartCoroutine(StopSoundAfterDuration(playDuration));  // play the first 2 sec
            StartCoroutine(SoundCooldownCoroutine());  // cool down
        }
    }

    IEnumerator StopSoundAfterDuration(float duration)
    {
        yield return new WaitForSeconds(duration);
        collisionAudioSource.Stop();  
    }

    IEnumerator SoundCooldownCoroutine()
    {
        soundOnCooldown = true;  
        yield return new WaitForSeconds(soundCooldown);  
        soundOnCooldown = false; 
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        if (movementAxis == Vector3.right || movementAxis == Vector3.left)
        {
            Gizmos.DrawRay(transform.position, Vector3.right * detectionDistance);  
            Gizmos.DrawRay(transform.position, Vector3.left * detectionDistance);   
        }
        else if (movementAxis == Vector3.forward || movementAxis == Vector3.back)
        {
            Gizmos.DrawRay(transform.position, Vector3.forward * detectionDistance);
            Gizmos.DrawRay(transform.position, Vector3.back * detectionDistance);   
        }
    }
}