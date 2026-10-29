using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private string sceneName;
    public void ChangeScene()
    {
        SceneManager.LoadScene(sceneName);
        PlayerManager.instance.SavePoints();
        PlayerManager.instance.playerScore = 0;
        Time.timeScale = 1f;
    }
}
