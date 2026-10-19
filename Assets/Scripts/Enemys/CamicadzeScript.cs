using UnityEngine;

public class CamicadzeScript : MonoBehaviour
{
    [SerializeField] private float lifetime;
    [SerializeField] private GameObject damageArea;
    void Update()
    {
        Boom();

        if(lifetime > 0)
        lifetime -= 1 * Time.deltaTime;
    }

    private void Boom()
    {
        if(lifetime < 0)
        {
            Destroy(gameObject);
            Instantiate(damageArea, transform.position, transform.rotation);
        }
    }
}
