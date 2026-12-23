using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator animator;
    private bool gameOver = false;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void Move(InputAction.CallbackContext context)
    {
        if (gameOver) return;
        Vector2 moveVector = context.ReadValue<Vector2>();
        if (moveVector.magnitude == 0)
        {
            animator.SetBool("Moving", false);
        }
        else
        {
            animator.SetBool("Moving", true);
            if (moveVector.y > 0f) animator.Play("WalkUp");
            if (moveVector.y < 0f) animator.Play("WalkDown");
            if (moveVector.x > 0f) animator.Play("WalkRight");
            if (moveVector.x < 0f) animator.Play("WalkLeft");
        }
    }

    private void OnGameOver()
    {
        gameOver = true;
    }

    private void Attack()
    {
        animator.SetTrigger("Attack");
    }

    private void OnEnable()
    {
        PlayerController.onAttack += Attack;
        PlayerController.onGameOver += OnGameOver;
    }

    private void OnDisable()
    {
        PlayerController.onAttack -= Attack;
        PlayerController.onGameOver -= OnGameOver;
    }
}
