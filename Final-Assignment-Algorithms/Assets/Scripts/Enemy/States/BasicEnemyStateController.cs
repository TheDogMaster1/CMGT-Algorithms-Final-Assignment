using CMGTSA.FSM;
using UnityEngine;

public class BasicEnemyStateController : MonoBehaviour
{
    [SerializeField]
    private Blackboard blackBoard;

    private AbstractEnemyMovingStrategy movingStrategy;

    private BasicEnemyFSM enemyFSM;
    private void OnEnable()
    {
        movingStrategy = GetComponent<AbstractEnemyMovingStrategy>();
        blackBoard.target = FindAnyObjectByType<PlayerController>().transform;

        if (enemyFSM == null)
        {
            enemyFSM = new BasicEnemyFSM(movingStrategy, ref blackBoard);
        }

        enemyFSM.Enter();
    }

    void Update()
    {
        enemyFSM.Step();
    }
}
