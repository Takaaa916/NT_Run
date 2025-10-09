using System.IO;
using UnityEditor;
using UnityEngine;

namespace HyperCasualStarterKit
{
    public class ScreenshotTool : MonoBehaviour
    {
        // Tooltip
        [Header("^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^")]
        [Space(-15)]
        [Header("--- Screenshot Tool ---")]
        [Header("Note:")]
        [Space(-10)]
        [Header("   This tool allows you")]
        [Space(-10)]
        [Header("   to take full resolution")]
        [Space(-10)]
        [Header("   screenshots.")]
        [Header("   The tool creates and")]
        [Space(-10)]
        [Header("   saves screenshots in")]
        [Space(-10)]
        [Header("   Assets/Screenshots")]
        [Space(-10)]
        [Header("   folder.")]
        [Header("   You can change the")]
        [Space(-10)]
        [Header("   screenshot key, by")]
        [Space(-10)]
        [Header("   default it's 'K' ")]
        [Space(-5)]
        [Header("^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^")]
        [Space(15)]
        // Tooltip

        public char screenshotKey = 'k';
        private string _path;
        private string directoryName = "Assets/Screenshots";
        private bool _atLeastOneScreenshotTaken;

        void Update()
        {
            if (Input.GetKeyDown(screenshotKey.ToString()))
            {
                DirectoryInfo screenshotDirectory = Directory.CreateDirectory(directoryName);
                _path = "screenshot ";
                _path += System.Guid.NewGuid().ToString() + ".png";
                string fullPath = Path.Combine(screenshotDirectory.FullName, _path);
                ScreenCapture.CaptureScreenshot(fullPath);
                _atLeastOneScreenshotTaken = true;
            }
        }
        private void OnDisable()
        {
#if UNITY_EDITOR
            if (_atLeastOneScreenshotTaken) AssetDatabase.Refresh();
#endif
        }
    }
}