using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HyperCasualStarterKit
{
    [ExecuteInEditMode]
    public class ColorSpaceCheck : MonoBehaviour
    {
        // Tooltip
        [Header("^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^")]
        [Space(-15)]
        [Header("--- Color Space Check ---")]
        [Header("Note:")]
        [Space(-10)]
        [Header("   This script checks whether")]
        [Space(-10)]
        [Header("   you have the Color Space")]
        [Space(-10)]
        [Header("   set to 'Linear'.")]
        [Header("   If not, it informs you")]
        [Space(-10)]
        [Header("   about it.")]
        [Header("   Feel free to delete this")]
        [Space(-10)]
        [Header("   script if you didn't see")]
        [Space(-10)]
        [Header("   any notifications about it.")]
        [Space(-5)]
        [Header("^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^")]
        [Space(15)]
        // Tooltip

        public GameObject SwitchToLinearText;
        private void Update()
        {
#if UNITY_EDITOR
            if (PlayerSettings.colorSpace != ColorSpace.Linear)
            {
                SwitchToLinearText.SetActive(true);
            }
            else
            {
                SwitchToLinearText.SetActive(false);
            }
#endif
        }
    }
}
