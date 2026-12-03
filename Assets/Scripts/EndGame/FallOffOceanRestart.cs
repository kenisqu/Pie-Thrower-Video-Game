using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; 

public class FallOffOceanRestart : MonoBehaviour
{
    public LayerMask playerLayers;  

    private void OnTriggerEnter(Collider other)
    {

        if ((playerLayers.value & (1 << other.gameObject.layer)) > 0)
        {

            SceneManager.LoadScene("MainMenu");
        }
    }
}