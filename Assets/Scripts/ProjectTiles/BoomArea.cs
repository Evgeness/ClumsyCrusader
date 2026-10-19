using UnityEngine;

public class BoomArea : MonoBehaviour
{
    void Start()
    {
       Destroy(gameObject, 1f); 
    }
}
