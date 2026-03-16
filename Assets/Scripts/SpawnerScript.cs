using Unity.VisualScripting;
using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    [SerializeField] GameObject[] fishArray = new GameObject[9];
    [SerializeField] float spawnTime = 4f;
    private float timer = 0;
    private float heightOffset = 5f;
    void Start()
    {
        timer = 3.5f;
    }

    void Update()
    {
        SpawnEnemy();
    }

    void SpawnEnemy()
    {
        if (timer <= spawnTime)
            timer += Time.deltaTime;
        else
        {
            int fishIndex = Random.Range(0, fishArray.Length);
            float highestPoint = transform.position.y + heightOffset;
            float lowestPoint = transform.position.y - heightOffset;
            Vector3 spawnLocation = new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), transform.position.z);
            print(fishIndex);
            Instantiate(fishArray[fishIndex], spawnLocation, transform.rotation);
            timer = Random.Range(0f, 2f);
        }
            
    }
}
