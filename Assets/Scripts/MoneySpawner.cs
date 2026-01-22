using UnityEngine;

public class MoneySpawner : MonoBehaviour
{
    public GameObject[] moneyStacks;
    public float timeTillSpawn;
    public AudioClip moneySpawn;

    private float spawnTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int player_number = MainMenu.instance.GetNumberofPlayers();
        spawnTimer = timeTillSpawn - player_number;
    }

    // Update is called once per frame
    void Update()
    {
        if (MainMenu.instance.state == MainMenu.GameState.Pause)
            return;

        spawnTimer -= Time.deltaTime;
        if(spawnTimer < 0)
        {
            int player_number = MainMenu.instance.GetNumberofPlayers();
            spawnTimer = timeTillSpawn - player_number;
            int moneypicker = Random.Range(0, 20);
            var position = new Vector3(Random.Range(-10.0f, 10.0f), 0.1f, Random.Range(-10.0f, 10.0f));

            if (moneypicker <= 7)
            {
                Instantiate(moneyStacks[0], position, Quaternion.identity);
            }
            else if(moneypicker <= 13)
            {
                Instantiate(moneyStacks[1], position, Quaternion.identity);
            }
            else if (moneypicker <= 17)
            {
                Instantiate(moneyStacks[2], position, Quaternion.identity);
            }
            else 
            {
                Instantiate(moneyStacks[3], position, Quaternion.identity);
            }
            SFXManager.instance.PlaySFXClip(moneySpawn, transform, 0.7f);
        }
       

    }
}
