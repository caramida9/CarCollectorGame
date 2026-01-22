using UnityEngine;
using System.Collections;
using TMPro;


public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float turnSpeed = 180f;
    private Vector3 targetPosition;
    private bool hasTarget = false;

    private int money;
    private float currentMoveSpeed;
    private float boostSpeed = 5.0f;
    private float boostDuration = 2.0f;
    Coroutine boostRoutine;

    public TextMeshProUGUI moneyText;

    //audio
    public AudioClip carStart;
    public AudioClip carMoving;
    public AudioClip carCollision;

    void SetTargetPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            targetPosition = hit.point;
            hasTarget = true;
        }
    }

    IEnumerator SpeedBoostCoroutine()
    {
        float boostedSpeed = moveSpeed + boostSpeed;
        currentMoveSpeed = boostedSpeed;

        float elapsed = 0f;

        while (elapsed < boostDuration)
        {
            elapsed += Time.deltaTime;
            currentMoveSpeed = Mathf.Lerp(boostedSpeed, moveSpeed, elapsed / boostDuration);
            yield return null;
        }

        currentMoveSpeed = moveSpeed;
    }

    void ApplySpeedBoost()
    {
        if (boostRoutine != null)
            StopCoroutine(boostRoutine);

        SFXManager.instance.PlaySFXClip(carMoving, transform, 0.7f);
        boostRoutine = StartCoroutine(SpeedBoostCoroutine());
    }
    void HandleInput()
    {
        if (Input.GetMouseButton(0))
        {
            if (Input.GetMouseButtonDown(0))
            {
                ApplySpeedBoost();
            }
            SetTargetPosition();
        }
    }

    void Drive()
    {
        if (!hasTarget)
            return;

        // Direction on XZ plane only
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        // Stop if close
        if (direction.magnitude < 0.5f)
        {
            hasTarget = false;
            return;
        }

        // Rotate towards target
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );

        // Move forward
        transform.position += transform.forward * currentMoveSpeed * Time.deltaTime;
        currentMoveSpeed = Mathf.Lerp(currentMoveSpeed, moveSpeed, Time.deltaTime);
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
        currentMoveSpeed = moveSpeed;
        money = 0;
        SetCountText();
        SFXManager.instance.PlaySFXClip(carStart, transform, 0.7f);
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
        Drive();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Money"))
        {
            MoneyPickup moneypickup = other.gameObject.GetComponent<MoneyPickup>();
            money += moneypickup.value;
            moneypickup.Collect();
        }
        if(other.gameObject.CompareTag("Neutral Car"))
        {
            SFXManager.instance.PlaySFXClip(carCollision, transform, 0.7f);
            money -= 10;
        }
        SetCountText();
    }
}
