using System;
using UnityEngine;

public enum DogMode
{
    NORMAL = 0,
    ALERT
}
namespace CMGTSA.FSM
{
    /// <summary>
    /// Controls a global mode for all dogs, when the player enters/stays in
    /// any dog's collider trigger mode is switched to ALERT, and after alertDuation
    /// the mode is switched back to NORMAL.
    /// </summary>
    public class DogModeController : MonoBehaviour
    {
        public static float alertTime = 0f;
        [SerializeField]
        private float alertDuation = 60f;
        private static DogMode _dogMode;
        public static DogMode dogMode
        {
            set
            {
                //Reset the timer if dogmode is alert
                if (value == DogMode.ALERT)
                    alertTime = 0f;
                if (value != _dogMode)
                {
                    _dogMode = value;
                    onDogModeChanged?.Invoke(value);
                }
            }
            get => _dogMode;
        }

        public static Action<DogMode> onDogModeChanged;


        private void Update()
        {
            if (dogMode == DogMode.ALERT)
            {
                if (alertTime < alertDuation)
                {
                    alertTime += Time.deltaTime;
                    if (alertTime > alertDuation)
                    {
                        dogMode = DogMode.NORMAL;
                    }
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && !PlayerController.hidden)
            {
                dogMode = DogMode.ALERT;
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (other.CompareTag("Player") && !PlayerController.hidden)
            {
                dogMode = DogMode.ALERT;
            }
        }
    }
}
