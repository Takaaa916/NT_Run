using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HyperCasualStarterKit
{
    public class RestartLevel : MonoBehaviour
    {
        public string currentSceneName;
        public void Restart()
        {
            SceneManager.LoadScene(currentSceneName);
        }
    }
}
