using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameStarter : MonoBehaviour
{
    public void StartGame()
    {
        //Debug.Log("george button clicked\n");
        SceneManager.LoadScene("BattleScene");
        Time.timeScale = 1f;
    }

}
