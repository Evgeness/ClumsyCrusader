using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int enemyHealth;  
    [SerializeField] private float pushForce;
    private Rigidbody2D enemyBody;
    private bool canHit;  
    void Start()
    {
        enemyBody = gameObject.GetComponent<Rigidbody2D>();
        canHit = true;
    }


    void Update()
    {
        if(enemyHealth <= 0)
        {
            Destroy(gameObject);
            PlayerManager.instance.playerScore += 100;
        }

     
    }

    private void OnTriggerEnter2D(Collider2D other)
    { 

        if(other.CompareTag("Swing") && canHit == true)
        {
          enemyHealth -= 1;
          enemyBody.AddForce(Vector2.up.normalized * pushForce, ForceMode2D.Impulse);
          SoundManager.instance.SoundPlay();

          canHit = false;
        }

        if(other.CompareTag("BoomArea"))
        {
            enemyHealth -= 10;
            PlayerManager.instance.playerScore += 150;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Swing"))
        {
            canHit = true;
        }
    }

    
}
