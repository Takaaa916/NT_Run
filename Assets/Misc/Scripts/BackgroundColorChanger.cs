using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace HyperCasualStarterKit
{

    [ExecuteInEditMode]
    public class BackgroundColorChanger : MonoBehaviour
    {
        // Tooltip
        [Header("^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^")]
        [Space(-15)]
        [Header("--- Background Color Changer ---")]
        [Header("Note:")]
        [Space(-10)]
        [Header("   You configure your")]
        [Space(-10)]
        [Header("   background color here.")]
        [Space(-5)]
        [Header("^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^")]
        [Space(15)]
        // Tooltip

        public Material buildingsMaterial;
        public Color bgColor, buildingsColor;
        private Color _cachedBGColor, _cachedBuildingsColor;

        void Awake()
        {
            _cachedBuildingsColor = buildingsColor;
            _cachedBGColor = bgColor;
        }

        void Update()
        {
            if (bgColor != _cachedBGColor || buildingsColor != _cachedBuildingsColor)
            {
                _cachedBGColor = bgColor;
                ApplyColorToBG();
            }
        }
        private void ApplyColorToBG()
        {
            foreach (Camera cam in FindObjectsOfType<Camera>(true))
            {
                cam.backgroundColor = bgColor;
            }
            RenderSettings.fogColor = bgColor;
            buildingsMaterial.color = buildingsColor;
            buildingsMaterial.SetColor("_EmissionColor", buildingsColor / 1.3f);
        }
    }
}
