using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class AiBoomerang : MonoBehaviour
{
    public float destroyTime = 2f;
    private RestartGameToggle canvasScript;
    public float animationLength = 2.0f;
    private GameObject player;
    private GameObject AI_Player;
    private PlayerInput playerInput;
    Animator animator;
    private void Awake()
    {
        player = GameObject.Find("Player-bagHead");
        AI_Player = GameObject.Find("AI_Player");
        animator = player.GetComponent<Animator>();
        playerInput = player.GetComponent<PlayerInput>();
    }

    void Start()
    {
        Destroy(gameObject, destroyTime);
        GameObject restartCanvas = GameObject.Find("GameLose");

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
        if (collision.gameObject.tag == "Player")
        {
            Destroy(AI_Player);

            if (canvasScript != null)
            {
                canvasScript.ToggleMenu();
            }
            if (animator != null)
            {
                animator.SetTrigger("Lose");
                playerInput.actions.Disable();
                StartCoroutineOnCanvas(ExecuteAfterAnimation(animationLength)); // Start the Coroutine
            }           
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