using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Transform target;
    private float speed;
    private float damage;

    private Vector3 movementVector;

    private Rigidbody2D rb;
    
    public void Init(Transform pTarget, float pSpeed, float pDamage)
    {
        target = pTarget;
        speed = pSpeed;
        damage = pDamage;
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        movementVector = target.position - transform.position;
        transform.forward = rb.linearVelocity;
    }

    private void FixedUpdate()
    {
        rb.AddForce(movementVector.normalized * speed, ForceMode2D.Force);
    }
}
