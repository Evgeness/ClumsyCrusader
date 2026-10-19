using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public int playerScore;
    public float levels;
    public int lives;
    public static PlayerManager instance;

    void Start()
    {
        instance = this;
        lives = 3;
    }

    void FixedUpdate()
    {
        if(GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        levels++;
    }
}
