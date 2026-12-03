using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoodFence : MonoBehaviour
{
    public Transform fence;         
    public float speed = 5f;        
    public float detectionDistance = 4f;
    public AudioClip woodFenceSound;

    private Vector3 initialPosition; 
    private Vector3 targetPosition;
    private AudioSource audioSource;
    private bool isFenceOpen = false;




    void Start()
    {

        initialPosition = new Vector3(fence.position.x, 6f, fence.position.z);

  
        targetPosition = new Vector3(fence.position.x, 12f, fence.position.z);


        fence.position = initialPosition;
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = woodFenceSound;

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
            if (!isFenceOpen) // If the fence is closed, play open sound
            {
                audioSource.Play();
                isFenceOpen = true;
            }
            fence.position = Vector3.Lerp(fence.position, targetPosition, speed * Time.deltaTime);
        }
        else
        {
            if (isFenceOpen) // If the fence is open, play close sound
            {
                audioSource.Play();
                isFenceOpen = false;
            }
            fence.position = Vector3.Lerp(fence.position, initialPosition, speed * Time.deltaTime);
        }
    }





}
