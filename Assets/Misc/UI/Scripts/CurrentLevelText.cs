using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace HyperCasualStarterKit
{
    public class CurrentLevelText : MonoBehaviour
    {
        public int levelModifier;
        void Start()
        {
            int level = PlayerPrefs.GetInt("CurrentLevel", 1) + levelModifier;
            GetComponent<TextMeshProUGUI>().text = "Level " + level;
        }
    }
}
