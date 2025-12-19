using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class SloMoPostPro : MonoBehaviour
{
    private Volume vol;

    // Start is called before the first frame update
    void Start()
    {
        vol = GetComponent<Volume>();
        vol.weight = 0;
    }

    // Update is called once per frame
    void Update()
    {
        vol.weight = 1 - Time.timeScale * Time.timeScale;
    }
}
