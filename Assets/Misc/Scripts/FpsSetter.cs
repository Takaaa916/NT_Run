using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FpsSetter : MonoBehaviour
{
    [Header("^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^")]
    [Space(-15)]
    [Header("--- FPS Setter ---")]
    [Header("Note:")]
    [Space(-10)]
    [Header("   This tool allows you")]
    [Space(-10)]
    [Header("   to set target fps")]
    [Space(-10)]
    [Header("   for mobile devices.")]
    [Header("   It needs to be done")]
    [Space(-10)]
    [Header("   because default fps")]
    [Space(-10)]
    [Header("   on mobile devices is")]
    [Space(-10)]
    [Header("   25fps. Which can look")]
    [Space(-10)]
    [Header("   laggy and unpleasant")]
    [Space(-10)]
    [Header("   to the user.")]
    [Header("   Feel free to set it to")]
    [Space(-10)]
    [Header("   any fps you want though.")]
    [Space(-5)]
    [Header("^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^")]
    [Space(15)]

    [Min(0)] public int targetDeviceFPS = 60;
    void Awake()
    {
        Application.targetFrameRate = targetDeviceFPS;
#if UNITY_EDITOR
        Application.targetFrameRate = 0;
#endif
    }
}
