using Unity.VisualScripting;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public int playerScore;
    public int scoreRecord;
    public int lives;
    public static PlayerManager instance;

    void Awake()
    { 
      if(instance != null)
      {
        Destroy(gameObject);
        return;
      }

      lives = 3;

      instance = this;
      DontDestroyOnLoad(gameObject);
      scoreRecord = PlayerPrefs.GetInt("Points", 0);
    }

  public void SavePoints()
  {
    if(playerScore > scoreRecord)
    {
      scoreRecord = playerScore;
      PlayerPrefs.SetInt("Points", scoreRecord);
      PlayerPrefs.Save();
    }    
  }

  public void DeleteRecord()
  {
    PlayerPrefs.DeleteKey("Points");
  }
}
