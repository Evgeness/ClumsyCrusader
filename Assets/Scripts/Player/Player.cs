using System.Collections;
using System.Data;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject swing;
    private bool canhit;
    void Awake()
    {
       swing.SetActive(false);
       PlayerManager.instance.lives = 3;
       StartCoroutine(SwingSword());
       canhit = true;
    }

    
    void FixedUpdate()
    {
       OnMouseDrag();

       Debug.LogFormat($"меня могут ударить?:{canhit}");
    }

    private void OnMouseDrag() 
    {
        Vector3 mousePosition = Input.mousePosition;

        // Проверяем, что координаты не бесконечны и не NaN
        if (float.IsInfinity(mousePosition.x) || float.IsInfinity(mousePosition.y) ||
            float.IsNaN(mousePosition.x) || float.IsNaN(mousePosition.y))
        {
            return; // Пропускаем этот кадр
        }


        mousePosition.z = -Camera.main.transform.position.z;
        Vector3 target = Camera.main.ScreenToWorldPoint(mousePosition);
        transform.position = new Vector3(target.x, target.y, transform.position.z);
    }

    private IEnumerator SwingSword()
    {
        while(true)
        {
            swing.SetActive(true); 
            yield return new WaitForSeconds(0.3f);

            swing.SetActive(false);
            yield return new WaitForSeconds(0.3f);
        }
    }

    private IEnumerator TakeDamage()
    {
        if(canhit)
        {
            canhit = false;
            yield return new WaitForSeconds(2f);
            canhit = true;
        }
       
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("BoomArea") || collision.CompareTag("FireBall") || collision.CompareTag("SkeletonSwing"))
        {
            if(canhit == true)
            {
              PlayerManager.instance.lives -= 1;
            }

            StartCoroutine(TakeDamage());
        }
    }
}
