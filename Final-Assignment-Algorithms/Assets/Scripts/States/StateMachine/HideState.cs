using UnityEngine;

namespace CMGTSA.FSM
{
    /// <summary>
    /// A state that hides the visual.
    /// </summary>
    public class HideState : State
    {
        private GameObject visual;

        public HideState(GameObject pVisual)
        {
            visual = pVisual;
        }

        public override void Enter()
        {
            base.Enter();
            visual.SetActive(false);
        }

        public override void Exit()
        {
            base.Exit();
            visual.SetActive(true);
        }
    }
}