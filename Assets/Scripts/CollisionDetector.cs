using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace HyperCasualStarterKit
{
    public class CollisionDetector : MonoBehaviour
    {
        //public UnityEvent finishReachedEvent;
        //public UnityEvent obstacleHitEvent;
        public GameObject winObject;
        public GameObject confettinExplosion;
        public GameObject fillBarLevelCanvas;
        public GameObject loseObject;
        public Animator cameraMover;
        private HorizontalMovement horizontalMovement;

        void Start()
        {
            horizontalMovement = GetComponent<HorizontalMovement>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.name.Equals("FinishHitbox"))
            {
                //finishReachedEvent.Invoke();
                winObject.SetActive(true);
                cameraMover.SetTrigger("Finish");
                horizontalMovement.FinishReached();
                confettinExplosion.SetActive(true);
            }
            else if (other.name.Equals("ObstacleHitbox"))
            {
                //obstacleHitEvent.Invoke();
                loseObject.SetActive(true);
                horizontalMovement.KillPlayer();
            }
        }
    }
}
