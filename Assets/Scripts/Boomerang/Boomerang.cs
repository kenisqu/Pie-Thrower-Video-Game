using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Boomerang : MonoBehaviour
{
    public float destroyTime = 2f;
    private RestartGameToggle canvasScript;
    public float animationLength = 2.0f;
    Animator animator;
    private GameObject player;
    private PlayerInput playerInput;
    private void Awake()
    {
        player = GameObject.Find("Player-bagHead");
        animator = player.GetComponent<Animator>();
        playerInput = player.GetComponent<PlayerInput>();
    }

    void Start()
    {
        Destroy(gameObject, destroyTime);
        GameObject restartCanvas = GameObject.Find("GameEnd");
        if (restartCanvas != null)
        {
            canvasScript = restartCanvas.GetComponent<RestartGameToggle>();
        }
    }

    private IEnumerator ExecuteAfterAnimation(float delay)
    {
        yield return new WaitForSeconds(delay);
        // Time.timeScale = 0f;

    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "AIPlayer")
        {
            //Destroy(collision.gameObject);
            if (canvasScript != null)
            {
                canvasScript.ToggleMenu();
            }
            if (animator != null)
            {
                animator.SetTrigger("Win");
                playerInput.actions.Disable();
                StartCoroutineOnCanvas(ExecuteAfterAnimation(animationLength)); // Start the Coroutine
            }
            Destroy(collision.gameObject);
        }
        
    }
    private void StartCoroutineOnCanvas(IEnumerator coroutine)
    {
        if (canvasScript != null)
        {
            canvasScript.StartCoroutine(coroutine);
        }
    }
}
