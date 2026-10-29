using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreUI;
    [SerializeField] private TextMeshProUGUI levelsUI;
    [SerializeField] private TextMeshProUGUI livesUI;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private TextMeshProUGUI finalPoints;
    [SerializeField] private GameObject header;
    [SerializeField] private GameObject pause;

    private int levels;
    private bool hasEnemys = true;
    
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
        levelsUI.text = $"Level:{levels}";
        livesUI.text = $"Lives:{PlayerManager.instance.lives}";

        if(PlayerManager.instance.lives <= 0)
        {
            gameOverScreen.SetActive(true);
            Time.timeScale = 0f;
        }

        if(pause.activeSelf == true)
        {
            header.SetActive(false);
        }
        else
        {
            header.SetActive(true);
        }

        if(GameObject.FindGameObjectsWithTag("Enemy").Length > 0)
        {
            hasEnemys = true; 
        }

        if(GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            hasEnemys = false; 
        }

        StartCoroutine(LevelsUI());

    }

    public void RestartButton()
    {    
        gameOverScreen.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        PlayerManager.instance.SavePoints();
        PlayerManager.instance.playerScore = 0;
    }

    private IEnumerator LevelsUI()
    {
        if(hasEnemys == false)
        {
            yield return new WaitForSeconds(0.1f);
            levels++; 
        }
    }
}
