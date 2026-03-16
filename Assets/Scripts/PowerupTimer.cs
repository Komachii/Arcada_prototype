using UnityEngine;

public class PowerupTimer : MonoBehaviour
{
    [SerializeField] GameObject[] powerups = new GameObject[6];
    [SerializeField] PlayerController playerController;
    float spawnScore = 40f;
    float spawnIncrement = 40f;
    int randomPU;
    void Start()
    {
        
    }

    void Update()
    {
        SpawnPowerup();
    }

    void SpawnPowerup()
    {
        if (playerController.absolutescore == spawnScore)
        {
            spawnScore += spawnIncrement;
            print(spawnScore);
            foreach(var i in powerups)
            {
                if(i != null && i.activeInHierarchy)
                {
                    print("powerup already available!");
                    return;
                }
            }
            randomPU = Random.Range(0, powerups.Length);
            print(randomPU);
            if (randomPU <= 3 && !playerController.shieldActive)
            {
                powerups[randomPU].SetActive(true);
                return;
            }
            else if (randomPU > 3 && !playerController.slowActive)
            {
                powerups[randomPU].SetActive(true);
                return;
            }

        }
    }
}
