using CMGTSA.FSM;
using UnityEngine;

public class AttackingEnemyStateController : MonoBehaviour
{
    [SerializeField]
    private Blackboard blackBoard;

    private AbstractEnemyMovingStrategy movingStrategy;

    private AttackingEnemyFSM enemyFSM;
    private void OnEnable()
    {
        movingStrategy = GetComponent<AbstractEnemyMovingStrategy>();
        blackBoard.target = FindAnyObjectByType<PlayerController>().transform;

        if (enemyFSM == null)
        {
            enemyFSM = new AttackingEnemyFSM(movingStrategy, ref blackBoard);
        }

        enemyFSM.Enter();
    }

    void Update()
    {
        enemyFSM.Step();            
    }
}
