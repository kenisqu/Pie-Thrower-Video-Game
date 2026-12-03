using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RestartGameToggle : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            Debug.LogError("CanvasGroup component not found!");
        }
    }

    public void ToggleMenu()
    {
        if (canvasGroup.interactable)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            //Time.timeScale = 1f;
        }
        else
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            //Time.timeScale = 0f;
        }
    }

}
