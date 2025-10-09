using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HyperCasualStarterKit
{
    public class LevelFillBar : MonoBehaviour
    {
        private Transform _playerPos, _finPos;
        private float _distance;
        private Image fillBar;
        private void Start()
        {
            fillBar = GetComponent<Image>();
        }
        public void GetTransforms(Transform playerPosition, Transform finishPosition)
        {
            _playerPos = playerPosition;
            _finPos = finishPosition;
            _distance = _finPos.position.z - _playerPos.position.z;
        }
        void Update()
        {
            fillBar.fillAmount = (_playerPos.position.z / _distance);
        }
    }
}
