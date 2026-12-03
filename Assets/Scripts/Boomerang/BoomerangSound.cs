using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoomerangSound : MonoBehaviour
{
    public AudioClip shootSE;
    public AudioClip collisionSE;

    public float speedLimit = 10f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.PlayOneShot(shootSE);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            float collisionSpeed = collision.relativeVelocity.magnitude;
            if (collisionSpeed > speedLimit)
            {
                audioSource.PlayOneShot(collisionSE);
            }
        }
    }
}
