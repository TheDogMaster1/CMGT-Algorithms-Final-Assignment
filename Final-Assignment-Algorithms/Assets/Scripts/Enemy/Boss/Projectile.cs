using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Transform target;
    [SerializeField]
    private float speed;
    [SerializeField, Min(-1)]
    private float aliveTime;
    private int damage;

    private Vector3 movementVector;

    private Animator animator;
    private Rigidbody2D rb;
    
    public void Init(Transform pTarget, int pDamage)
    {
        target = pTarget;
        damage = pDamage;
        if (aliveTime > -1) StartCoroutine(DestroyWithATimer(aliveTime));
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (speed == 0) return;
        movementVector = target.position - transform.position;
        Debug.DrawRay(transform.position, movementVector.normalized, Color.yellow);
        transform.up = rb.linearVelocity;
    }

    private void FixedUpdate()
    {
        if (speed == 0) return;
        rb.AddForce(movementVector.normalized * speed, ForceMode2D.Force);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            EventBus<PlayerHitEvent>.Publish(new PlayerHitEvent(transform.position, damage));
        }
        StartCoroutine(DestroyWithATimer(0));
    }
    
    private IEnumerator DestroyWithATimer(float pLifeTime)
    {
        if (pLifeTime > 0) yield return new WaitForSeconds(pLifeTime);
        speed = 0;
        rb.linearVelocity = Vector3.zero;
        animator.Play("Hit");
        yield return new WaitForSeconds(animator.GetCurrentAnimatorClipInfo(0).Length);
        Destroy(gameObject);
    }
}
