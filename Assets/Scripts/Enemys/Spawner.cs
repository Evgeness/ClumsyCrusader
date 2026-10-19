using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> spawnPoints;
    [SerializeField] private List<GameObject> enemys;

    private bool _canSpawn;

    void Awake()
    {
        _canSpawn = true;
    }

    void FixedUpdate()
    {   
        if(_canSpawn == true)
        SpawnerSystem();
        

        if(GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        _canSpawn = true;
    }

    private void SpawnerSystem()
    {   
        for(int count = 0; count <= 6; count++)
        {
            int _idEnemy = Random.Range(0, 3);
            int _idPossition = Random.Range(0, 6);

            if(_idPossition == 6) return;

            Instantiate(enemys[_idEnemy], spawnPoints[_idPossition].transform.position, spawnPoints[_idPossition].transform.rotation);
            
            _canSpawn = false;
        }
    }
}
