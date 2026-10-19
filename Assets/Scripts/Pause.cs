using Unity.VisualScripting;
using UnityEngine;

public class Pause : MonoBehaviour
{
    [SerializeField] private GameObject pauseUI;

    public void ActivePause()
    {
        pauseUI.SetActive(true);
        Time.timeScale = 0f;
    }

    public void DisablePause()
    {
        pauseUI.SetActive(false);
        Time.timeScale = 1f;
    }
}
