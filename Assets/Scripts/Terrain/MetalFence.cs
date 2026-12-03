using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MetalFence : MonoBehaviour
{
    public Transform fence;        
    public float speed = 4f;       
    public float detectionDistance = 4f;
    public AudioClip metalFenceSound;


    private Vector3 initialPosition; 
    private Vector3 targetPosition;
    private AudioSource audioSource;


    private bool isFenceOpen = false;


    void Start()
    {

        initialPosition = new Vector3(0.35f, fence.position.y, fence.position.z);

        targetPosition = new Vector3(-3.25f, fence.position.y, fence.position.z);

        fence.position = initialPosition;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = metalFenceSound;

    }

    void Update()
    {

        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        bool isAnyPlayerClose = false;

 
        foreach (GameObject player in players)
        {
            if (Vector3.Distance(player.transform.position, fence.position) <= detectionDistance)
            {
                isAnyPlayerClose = true;
                break;
            }
        }


        if (isAnyPlayerClose)
        {
            if (!isFenceOpen)
            { audioSource.Play();
                isFenceOpen = true;
            }
            fence.position = Vector3.Lerp(fence.position, targetPosition, speed * Time.deltaTime);
        }
        else
        {
            if (isFenceOpen)
            { audioSource.Play();
                isFenceOpen = false;
            }
            fence.position = Vector3.Lerp(fence.position, initialPosition, speed * Time.deltaTime);
        }
    }
}
