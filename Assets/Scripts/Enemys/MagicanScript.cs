using System.Collections;
using UnityEngine;

public class MagicanScript : MonoBehaviour
{
    [SerializeField] private Transform shootPosition;
    [SerializeField] private GameObject fireball;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioSource shootSource;

    private bool _canShoot;

    void Start()
    {
        StartCoroutine(CastFireBall());
        _canShoot = false;
    }

    void Update()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if(player == null)
        return;

        if(_canShoot == true)
        {
            Shoot();
        }

        Vector2 direction = player.transform.position - shootPosition.transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle + 90f);

        shootPosition.rotation = Quaternion.RotateTowards(shootPosition.transform.rotation, targetRotation, 360 * Time.deltaTime);
    }

    private void Shoot()
    {
        Instantiate(fireball, shootPosition.position, shootPosition.rotation);

        if(shootSource.isPlaying)
        return;

        shootSource.PlayOneShot(shootSound);
    }

    private IEnumerator CastFireBall()
    {
        while(true)
        {
            _canShoot = true;
            yield return new WaitForSeconds(0.01f);
            _canShoot = false;
            yield return new WaitForSeconds(1.5f);
        }
    }
}
