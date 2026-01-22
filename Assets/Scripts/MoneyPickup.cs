using UnityEngine;

public class MoneyPickup : MonoBehaviour
{
    public int value = 1;
    public AudioClip moneyGrab;

    public void Collect()
    {
        // Optional: VFX / SFX here
        SFXManager.instance.PlaySFXClip(moneyGrab, transform, 0.7f);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //rotate money pickups
        transform.Rotate(new Vector3(0, 90, 0) * Time.deltaTime);
    }
}
