using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HyperCasualStarterKit
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform transformToFollow;
        public float followSpeed = 5f;
        [Range(1, 12)] public float horizontalReduction = 1.5f;
        public bool lockHorizontalAxis;
        private Vector3 _offset;
        void Start()
        {
            _offset = transform.position - transformToFollow.position;
        }

        void LateUpdate()
        {
            var targetPos = new Vector3(transformToFollow.position.x, transformToFollow.position.y, transformToFollow.position.z);
            if (lockHorizontalAxis) targetPos.x = 0;

            var targetPosXReduced = new Vector3(targetPos.x / horizontalReduction, targetPos.y, targetPos.z);
            transform.position = Vector3.Lerp(transform.position, targetPosXReduced + _offset, followSpeed * Time.deltaTime);

            // follow Z axis instantly
            transform.position = new Vector3(transform.position.x, transform.position.y, transformToFollow.position.z + _offset.z);
        }
    }
}
