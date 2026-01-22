using UnityEngine;

public class NeutralCarController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Vector3 targetPosition;
    public float moveSpeed = 4f;
    public float MaxLifeTime = 15f;

    private const float stoppingDistance = 1.0f;

    void Start()
    {
        Vector3 direction = targetPosition - transform.position;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = targetRotation;
    }

    // Update is called once per frame
    void Update()
    {
        MaxLifeTime -= Time.deltaTime;
        if (MaxLifeTime < 0)
        {
            Destroy(this.gameObject);
        }
    }

    private void FixedUpdate()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        Vector3 direction = (targetPosition - rb.position).normalized;

        if (Vector3.Distance(rb.position, targetPosition) < stoppingDistance)
        {
            Destroy(this.gameObject);
        }
        
        rb.linearVelocity = direction * moveSpeed;
    }
}
