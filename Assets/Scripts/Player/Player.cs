using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject swing;
    void Start()
    {
       swing.SetActive(false);
       StartCoroutine(SwingSword());
    }

    
    void Update()
    {
       OnMouseDrag();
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
            yield return new WaitForSeconds(0.5f);

            swing.SetActive(false);
            yield return new WaitForSeconds(0.5f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("BoomArea"))
        {
            PlayerManager.instance.lives -= 1;
        }

        if(collision.CompareTag("FireBall"))
        {
            PlayerManager.instance.lives -= 1;
        }

        if(collision.CompareTag("SkeletonSwing"))
        {
            PlayerManager.instance.lives -= 1;
        }
    }
}
