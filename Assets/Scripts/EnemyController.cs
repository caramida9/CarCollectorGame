using UnityEngine;
using TMPro;

public class EnemyController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 180f;
    public float avoidDistance = 4f;
    public LayerMask obstacleLayer;

    public enum DriverType
    {
        Cautious, // will stop if obstacle in front
        Dynamic   // will try to avoid obstacle
    }

    public DriverType type;
    public AudioClip honk;
    public AudioClip carCollision;

    Rigidbody rb;
    GameObject currentTarget;
    float repathTimer;
    const float timeToRepath = 0.75f;

    public GameObject uiSlot;
    public TextMeshProUGUI moneyText;
    private int money = 0;
    private float honkCooldown;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    GameObject FindClosestPickup()
    {
        GameObject[] pickups = GameObject.FindGameObjectsWithTag("Money");
        GameObject closest = null;
        float minDist = Mathf.Infinity;

        foreach (var p in pickups)
        {
            float dist = (p.transform.position - transform.position).sqrMagnitude;
            if (dist < minDist)
            {
                minDist = dist;
                closest = p;
            }
        }
        return closest;
    }

    void MoveTowards(Vector3 target)
    {
        Vector3 dir = (target - transform.position);
        dir.y = 0;
        dir.Normalize();

        Quaternion rot = Quaternion.LookRotation(dir);
        rb.MoveRotation(Quaternion.RotateTowards( transform.rotation, rot, rotationSpeed * Time.fixedDeltaTime));

        rb.linearVelocity = transform.forward * moveSpeed;
    }

    bool ObstacleAhead(out RaycastHit hit)
    {
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        return Physics.SphereCast(origin, 0.8f, transform.forward, out hit, avoidDistance, obstacleLayer);
    }

    void Avoid(RaycastHit hit)
    {
        Vector3 avoidDir = Vector3.Cross(hit.normal, Vector3.up);
        Quaternion rot = Quaternion.LookRotation(avoidDir);

        rb.MoveRotation(Quaternion.RotateTowards(transform.rotation, rot, rotationSpeed * Time.fixedDeltaTime));

        rb.linearVelocity = transform.forward * (moveSpeed * 0.7f);
    }

    void SetCountText()
    {
        if (money == 0)
            moneyText.text = "$0";
        else
            moneyText.text = "$" + money.ToString() + "K";
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        money = 0;
        honkCooldown = 0;
        uiSlot.SetActive(true);
        SetCountText();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        repathTimer -= Time.fixedDeltaTime;
        honkCooldown -= Time.fixedDeltaTime;

        if (repathTimer <= 0f || currentTarget == null)
        {
            currentTarget = FindClosestPickup();
            repathTimer = timeToRepath;
        }

        if (currentTarget == null)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        if (ObstacleAhead(out RaycastHit hit))
        {
            if(honkCooldown <0)
            {
                SFXManager.instance.PlaySFXClip(honk, transform, 0.7f);
                honkCooldown = timeToRepath;
            }

            if (type == DriverType.Dynamic)
                Avoid(hit);
            else
                rb.linearVelocity = Vector3.zero;
        }
        else
        {
            MoveTowards(currentTarget.transform.position);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Money"))
        {
            MoneyPickup moneypickup = other.gameObject.GetComponent<MoneyPickup>();
            money += moneypickup.value;
            moneypickup.Collect();
        }
        if (other.gameObject.CompareTag("Neutral Car"))
        {
            SFXManager.instance.PlaySFXClip(carCollision, transform, 0.7f);
            money -= 10;
        }
        SetCountText();
    }
}
