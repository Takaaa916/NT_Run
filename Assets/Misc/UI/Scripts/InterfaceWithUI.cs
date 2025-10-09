using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace HyperCasualStarterKit
{
    public class InterfaceWithUI : MonoBehaviour
    {
        // Tooltip
        [Header("^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^")]
        [Space(-15)]
        [Header("--- Interface With UI ---")]
        [Header("Note:")]
        [Space(-10)]
        [Header("   You configure your UI")]
        [Space(-10)]
        [Header("   events/settings here.")]
        [Space(-5)]
        [Header("^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^")]
        [Space(15)]
        // Tooltip
        public UnityEvent StartButtonEvent;
        [Space(25)]
        [Header("-Level Fill Bar Settings-")]
        [Header("Note:")]
        [Space(-10)]
        [Header("   This calculates the distance")]
        [Space(-10)]
        [Header("   between player and finish to")]
        [Space(-10)]
        [Header("   display fill level completion")]
        [Space(-10)]
        [Header("   bar correctly")]
        [Space(15)]
        public Transform finishObject;
        public Transform player;
        public LevelFillBar levelFillBar;

        private void Awake()
        {
            if (finishObject) ConfigureLevelFillBar();
        }
        private void ConfigureLevelFillBar()
        {
            levelFillBar.GetTransforms(player, finishObject);
        }
        public void ExecuteStartButtonEvent()
        {
            StartButtonEvent.Invoke();
        }
    }
}
