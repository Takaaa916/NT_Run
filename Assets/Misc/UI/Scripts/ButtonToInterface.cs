using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HyperCasualStarterKit
{
    public class ButtonToInterface : MonoBehaviour
    {
        private InterfaceWithUI _interfaceWithUI;
        void Start()
        {
            _interfaceWithUI = FindObjectOfType<InterfaceWithUI>();
        }

        public void ExecuteStartButtonEvent()
        {
            _interfaceWithUI.StartButtonEvent.Invoke();
        }
    }
}
