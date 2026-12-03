using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScene : MonoBehaviour
{
    // Start is called before the first frame update
    // Index or name of the next scene
    [SerializeField] private string nextSceneName;
    [SerializeField] private float delay = 3f; // Optional delay before switching scenes
    void Start()
    {
        //SceneManager.LoadScene("IntroScene");
        //SceneManager.LoadScene("MainMenu");
        StartCoroutine(LoadNextSceneAfterDelay());

    }

    // Coroutine to load the next scene after some delay
    private IEnumerator LoadNextSceneAfterDelay()
    {
        yield return new WaitForSeconds(delay); // Optional delay
        SceneManager.LoadScene(nextSceneName); // Load the next scene
    }

}
