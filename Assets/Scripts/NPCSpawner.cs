using UnityEngine;

public class NPCSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject npcCar;
    public float timeTillSpawn;

    private float spawnTimer;

    public enum Quadrant
    {
        NE,
        NW,
        SW,
        SE
    }

    Vector3 GetRandomPointInQuadrant(Quadrant q)
    {
        float minX = 0, maxX = 0, minZ = 0, maxZ = 0;

        switch (q)
        {
            case Quadrant.NE:
                minX = 0; maxX = 10;
                minZ = 0; maxZ = 10;
                break;

            case Quadrant.NW:
                minX = -10; maxX = 0;
                minZ = 0; maxZ = 10;
                break;

            case Quadrant.SW:
                minX = -10; maxX = 0;
                minZ = -10; maxZ = 0;
                break;

            case Quadrant.SE:
                minX = 0; maxX = 10;
                minZ = -10; maxZ = 0;
                break;
        }

        float x = Random.Range(minX, maxX);
        float z = Random.Range(minZ, maxZ);

        return new Vector3(x, 0f, z);
    }

    Quadrant GetOppositeQuadrant(Quadrant q)
    {
        switch (q)
        {
            case Quadrant.NE: return Quadrant.SW;
            case Quadrant.NW: return Quadrant.SE;
            case Quadrant.SW: return Quadrant.NE;
            case Quadrant.SE: return Quadrant.NW;
            default: return Quadrant.NE;
        }
    }

    void SpawnCar()
    {
        Quadrant startQuadrant = (Quadrant)Random.Range(0, System.Enum.GetValues(typeof(Quadrant)).Length);

        Quadrant destinationQuadrant = GetOppositeQuadrant(startQuadrant);

        Vector3 spawnPos = GetRandomPointInQuadrant(startQuadrant);
        Vector3 destinationPos = GetRandomPointInQuadrant(destinationQuadrant);
        Vector3 direction = destinationPos - spawnPos;
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        GameObject NeutralCar = Instantiate(npcCar, spawnPos, targetRotation);

        NeutralCar.GetComponent<NeutralCarController>().targetPosition = destinationPos;

        int speed = Random.Range(3, 5);

        NeutralCar.GetComponent<NeutralCarController>().moveSpeed = speed;
    }

    void Start()
    {
        spawnTimer = timeTillSpawn;
    }

    // Update is called once per frame
    void Update()
    {
        if (MainMenu.instance.state == MainMenu.GameState.Pause)
            return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer < 0)
        {
            spawnTimer = timeTillSpawn;

            SpawnCar();
        }
    }
}
