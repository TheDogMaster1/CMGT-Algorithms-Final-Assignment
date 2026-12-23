using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public abstract class AbstractEnemyHealthPresenter : EnemyObserver
{
    protected override void OnGameOver()
    {
        //nothing needed;
    }
}
