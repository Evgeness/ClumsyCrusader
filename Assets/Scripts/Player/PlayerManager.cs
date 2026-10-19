using Unity.VisualScripting;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public int playerScore;
    public float levels;
    public int lives;
    public static PlayerManager instance;

    private bool hasEnemys = true;

    void Start()
    {
        instance = this;
        lives = 3;
    }

    void Update()
    {
        if(GameObject.FindGameObjectsWithTag("Enemy").Length > 0)
        {
          hasEnemys = true; 
        }

        if(GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
          hasEnemys = false; 
        }
    
        if(hasEnemys == false)
        levels++;
    }
}
