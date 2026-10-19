using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SkeletonScript : MonoBehaviour
{
    
    [SerializeField] private Transform swingRotation;
    [SerializeField] private GameObject swing;

    private bool canHit;

    void Awake()
    {
        swing.SetActive(false);
    }

    void Update()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if(player == null)
        return;
        
        Vector2 direction = player.transform.position - swing.transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle + 90f);

        swingRotation.rotation = Quaternion.RotateTowards(swing.transform.rotation, targetRotation, 360 * Time.deltaTime);

        if(canHit == true)
        {
            StartCoroutine(SwingSword());
        }
    }

    private IEnumerator SwingSword()
    {   
        if(canHit)
        {
            swing.SetActive(true); 
            yield return new WaitForSeconds(0.5f);

            swing.SetActive(false);
            yield return new WaitForSeconds(0.5f);

        }
      
        
    }

    public void Hit()
    {
        canHit = true;
    }

    public void NoHit()
    {
        canHit = false;
    }
}
