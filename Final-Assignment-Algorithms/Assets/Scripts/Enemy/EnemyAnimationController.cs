using CMGTSA.FSM;
using UnityEngine;
using static UnityEditor.Timeline.TimelinePlaybackControls;

public class EnemyAnimationController : MonoBehaviour
{
    protected AbstractEnemyMovingStrategy strategy;
    protected Animator animator;
    void Awake()
    {
        animator = GetComponent<Animator>();
        strategy = GetComponent<AbstractEnemyMovingStrategy>();
    }

    protected void OnMove(Vector2 moveVector)
    {
        if (moveVector.magnitude == 0)
        {
            animator.SetBool("Moving", false);
        }
        else
        {
            animator.SetBool("Moving", true);
            animator.SetFloat("CurrentX", Mathf.Round(moveVector.x));
            animator.SetFloat("CurrentY", Mathf.Round(moveVector.y));
        }
    }

    public void OnAttack()
    {
        animator.Play("Attacking");
    }

    private void OnEnable()
    {
        strategy.onMove += OnMove;
    }

    private void OnDisable()
    {
        strategy.onMove -= OnMove;
    }
}
