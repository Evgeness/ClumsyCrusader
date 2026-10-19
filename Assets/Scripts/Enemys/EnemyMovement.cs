using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float stopDistance = 2f;

    void Update()
    {  
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if(player == null)
        return;

        float distance = Vector3.Distance(transform.position, player.transform.position);

        if(distance > stopDistance)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
        }
    }
}
