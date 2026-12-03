using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

[RequireComponent(typeof(Animator), typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    private Animator anim;
    private Rigidbody rb;

    private float movementX;
    private float movementY;

    public float speed = 10f;
    public float rotationSpeed = 4f;
    public float jumpForce = 4f;

    public Transform launchPoint;
    public GameObject boomerang;
    public float launchVelocity = 40f;

    public static event Action<Vector3> OnBoomerangFired;

    private bool isGrounded = true;

    public float resetTime = 3;
    private int mushroomCount = 0;
    public int maxMushroom = 1;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;

        //anim.SetFloat("moveX", movementX);
        //anim.SetFloat("moveY", movementY);

        if (movementX != 0 || movementY != 0)
        {
            anim.SetBool("Run", true);
        }
        else
        {
            anim.SetBool("Run", false);
        }
    }

    void OnJump()
    {
        if (isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            anim.SetTrigger("Jump");
        }
    }

    void OnFire()
    {
        if (mushroomCount < maxMushroom)
        {
            anim.SetTrigger("Throw");
            FireBoomerang();
            mushroomCount++;

            if (mushroomCount == 1)
            {
                StartCoroutine(ResetMushroomCountAfterDelay());
            }
        }
    }

    private void FireBoomerang()
    {
        var boomerangInstance = Instantiate(boomerang, launchPoint.position, Quaternion.LookRotation(-transform.up));
        Vector3 launchDirection = transform.forward;
        boomerangInstance.GetComponent<Rigidbody>().velocity = launchDirection * launchVelocity;
        OnBoomerangFired?.Invoke(launchPoint.position);
    }

    private void FixedUpdate()
    {
        float h = movementX;
        float v = movementY;

        h = h * Mathf.Sqrt(1f - 0.5f * v * v);
        v = v * Mathf.Sqrt(1f - 0.5f * h * h);

        Vector3 movement = new Vector3(h, 0.0f, v);
        rb.AddForce(movement * speed);
        if (movement != Vector3.zero) 
        {
            Quaternion toRoatation = Quaternion.LookRotation(movement, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRoatation, rotationSpeed);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
    IEnumerator ResetMushroomCountAfterDelay()
    {
        yield return new WaitForSeconds(resetTime);
        mushroomCount = 0;
    }
}
