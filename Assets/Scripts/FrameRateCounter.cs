using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// This script should be attached to SceneManager game object
public class FrameRateCounter : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI frameRateDisplay;

    public enum DisplayMode { FPS, MS }

    [SerializeField]
    DisplayMode displayMode = DisplayMode.FPS;

    int frames;         // Amount of frames being rendered
    float duration;     // Total duration run

    [SerializeField, Range(0.1f, 2f)]
    float sampleDuration = 1f;
    float bestDuration = float.MaxValue, worstDuration = 0f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        DisplayFrameRateOrDuration();
    }

    void DisplayFrameRateOrDuration()
    {
        float frameDuration = Time.unscaledDeltaTime;
        frames += 1;
        duration += frameDuration;

        bestDuration = Mathf.Min(bestDuration, frameDuration);
        worstDuration = Mathf.Max(worstDuration, frameDuration);

        if (duration >= sampleDuration)
        {
            if (displayMode == DisplayMode.FPS)
            {
                frameRateDisplay.SetText("FPS\nBst: {0:0}\nAvg: {1:0}\nWst: {2:0}",
                                         1f / bestDuration,
                                         frames / duration,
                                         1f / worstDuration);
            }
            else
            {
                frameRateDisplay.SetText("MS\nBst: {0:1}\nAvg: {1:1}\nWst: {2:1}",
                                         1000f * bestDuration,
                                         1000f * duration / frames,
                                         1000f * worstDuration);
            }

            frames = 0;
            duration = 0;
            bestDuration = float.MaxValue;
            worstDuration = 0f;
        }
    }
}   // End of class
