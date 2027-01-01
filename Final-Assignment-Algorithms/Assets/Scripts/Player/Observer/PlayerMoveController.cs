using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMoveController : PlayerObserver
{
    private Rigidbody2D rb;

    [SerializeField]
    private float movementSpeed;
    [SerializeField]
    private float kbForce;

    private Vector2 moveVector;

    private bool inKnockBack = false;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (!inKnockBack) rb.linearVelocity = moveVector * movementSpeed;
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveVector = context.ReadValue<Vector2>();
    }

    protected override void OnPlayerHit(PlayerData playerData, Vector3 hitPos, int damage)
    {
        if (hitPos == Vector3.zero) return;
        inKnockBack = true;
        Vector2 kbVector = (transform.position - hitPos).normalized;
        kbVector.x = Mathf.Round(kbVector.x);
        kbVector.y = Mathf.Round(kbVector.y);
        rb.AddForce(kbVector.normalized * kbForce, ForceMode2D.Impulse);
        Invoke("RegainControl", 0.07f);
    }

    protected override void OnLevelUp(PlayerData playerData)
    {
        //nothing needed;
    }

    protected override void OnHeal(PlayerData playerData)
    {
        //nothing needed;
    }

    protected override void OnGameOver()
    {
        movementSpeed = 0;
    }

    private void RegainControl()
    {
        inKnockBack = false;
    }
}
