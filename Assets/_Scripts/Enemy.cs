using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    public bool isDead = false;

    bool isHeld = false;

    Transform player;
    Rigidbody2D rb;
    SpriteRenderer sr;

    float shakeAmount = 0.025f;
    float shakeSpeed = 90f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (isDead) return;

        if (!isHeld)
            MoveTowardPlayer();
    }

    void MoveTowardPlayer()
    {
        if (player == null) return;

        Vector2 dir = (player.position - transform.position).normalized;
        rb.linearVelocity = dir * moveSpeed;
    }

    public void SetHeld(bool held)
    {
        isHeld = held;

        if (held)
        {
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true;
        }
        else
        {
            rb.isKinematic = false;
        }
    }

    public void HoldAt(Vector2 point)
    {
        transform.position = Vector2.Lerp(transform.position, point, 0.35f);

        float sx = Mathf.Sin(Time.time * shakeSpeed) * shakeAmount;
        float sy = Mathf.Cos(Time.time * shakeSpeed * 1.3f) * shakeAmount;

        transform.position += new Vector3(sx, sy, 0);
    }

    public void Kill()
    {
        if (isDead) return;

        isDead = true;
        isHeld = false;

        // Allow dissolve animation to run
        rb.isKinematic = true;
        rb.linearVelocity = Vector2.zero;

        StartCoroutine(Dissolve());
    }

    IEnumerator Dissolve()
    {
        float t = 0f;
        Color start = sr.color;

        while (t < 1f)
        {
            float fade = 1f - t;

            sr.color = new Color(start.r * fade, start.g * fade, start.b * fade, fade);
            transform.localScale = Vector3.one * fade;

            t += Time.deltaTime * 2f;
            yield return null;
        }

        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (isDead || isHeld) return;

        PlayerController p = col.collider.GetComponent<PlayerController>();
        if (p != null)
            p.TakeDamage(1);
    }
}
