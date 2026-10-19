using System;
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
    
    void Start()
    {
        Time.timeScale = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        scoreUI.text = PlayerManager.instance.playerScore.ToString();
        finalPoints.text = PlayerManager.instance.playerScore.ToString();
        levelsUI.text = PlayerManager.instance.levels.ToString();
        livesUI.text = PlayerManager.instance.lives.ToString();

        if(PlayerManager.instance.lives <= 0)
        {
            gameOverScreen.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void RestartButton()
    {    
        gameOverScreen.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
