using UnityEngine;

public class FireBall : MonoBehaviour
{
    void Update()
    {
       transform.Translate(Vector3.down * 3 * Time.deltaTime);
       Destroy(gameObject, 3f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
