using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Telekinesis")]
    public float maxPower = 100f;
    public float drainPerSecond = 20f;
    public float regenPerSecond = 25f;
    public float liftRange = 4f;
    public KeyCode powerKey = KeyCode.LeftShift;

    [Header("UI")]
    public Image powerFill;

    [Header("Health")]
    public int maxHp = 3;

    Rigidbody2D rb;
    Vector2 moveInput;

    float power;
    bool overloaded;
    int hp;

    Enemy heldEnemy;
    float holdDistance = 3.5f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        power = maxPower;
        hp = maxHp;
    }

    void Update()
    {
        moveInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;

        if (!overloaded && Input.GetKey(powerKey))
        {
            DrainPower();

            if (heldEnemy == null)
            {
                TryGrabEnemy();
                if (heldEnemy != null)
                    heldEnemy.SetHeld(true);
            }

            if (heldEnemy != null)
            {
                float dir = transform.localScale.x;
                Vector2 target = new Vector2(transform.position.x + dir * holdDistance, transform.position.y);
                heldEnemy.HoldAt(target);
            }
        }
        else
        {
            if (heldEnemy != null)
            {
                heldEnemy.Kill();
                heldEnemy = null;
            }

            if (!overloaded)
                RegenPower();
        }

        if (powerFill != null)
            powerFill.fillAmount = power / maxPower;
    }

    void FixedUpdate()
    {
        if (overloaded)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = moveInput * moveSpeed;
    }

    void TryGrabEnemy()
    {
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        float bestDist = float.MaxValue;

        foreach (Enemy e in enemies)
        {
            if (e.isDead) continue;

            float d = Vector2.Distance(transform.position, e.transform.position);
            if (d < liftRange && d < bestDist)
            {
                bestDist = d;
                heldEnemy = e;
            }
        }
    }

    void DrainPower()
    {
        if (overloaded) return;

        power -= drainPerSecond * Time.deltaTime;

        if (power <= 0f)
        {
            power = 0f;
            overloaded = true;

            if (heldEnemy != null)
            {
                heldEnemy.Kill();
                heldEnemy = null;
            }

            Invoke(nameof(Recover), 2f);
        }
    }

    void RegenPower()
    {
        power += regenPerSecond * Time.deltaTime;
        if (power > maxPower)
            power = maxPower;
    }

    void Recover()
    {
        overloaded = false;
        power = maxPower * 0.4f;
    }

    public void RefillPower()
    {
        power = maxPower;
        overloaded = false;
    }

    public void TakeDamage(int amount)
    {
        hp -= amount;
        if (hp <= 0)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.GameOver();
        }
    }
}
