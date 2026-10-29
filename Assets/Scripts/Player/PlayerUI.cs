using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreUI;
    [SerializeField] private TextMeshProUGUI livesUI;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private TextMeshProUGUI finalPoints;
    [SerializeField] private GameObject header;
    [SerializeField] private GameObject pause;
    
    void Awake()
    {
        gameOverScreen.SetActive(false);
        Time.timeScale = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        scoreUI.text = $"Points:{PlayerManager.instance.playerScore}";
        finalPoints.text = $"Points:{PlayerManager.instance.playerScore}";
        livesUI.text = $"Lives:{PlayerManager.instance.lives}";

        if(PlayerManager.instance.lives <= 0)
        {
            gameOverScreen.SetActive(true);
            Time.timeScale = 0f;
            return;
        }

        if(pause.activeSelf == true)
        {
            header.SetActive(false);
        }
        else
        {
            header.SetActive(true);
        }
    }

    public void RestartButton()
    {    
        gameOverScreen.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        PlayerManager.instance.SavePoints();
        PlayerManager.instance.playerScore = 0;
    }
}
