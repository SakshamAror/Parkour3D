using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private bool highFixedTimestep = true;

    // Time
    private float initialTimeScale = 0.1f;
    //


    void Start()
    {

        if (highFixedTimestep)
        {
            float refreshRate = (float)Screen.currentResolution.refreshRateRatio.value;
            Time.fixedDeltaTime = 1.0f / refreshRate;
        }
        Time.timeScale = initialTimeScale;
        Time.fixedDeltaTime = Time.fixedDeltaTime * Time.timeScale;
    }
}
