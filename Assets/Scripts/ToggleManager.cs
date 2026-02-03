using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToggleManager : MonoBehaviour
{
    [SerializeField]
    private AnimationCurve toggleAnimCurve;

    [SerializeField]
    private Color disabledBackgroundColor;
    private Vector3 disabledBGColor;

    [SerializeField]
    private Color enabledBackgroundColor;
    private Vector3 enabledBGColor;

    [SerializeField, Range(0.1f, 2f)]
    private float toggleDuration;

    [SerializeField]
    private Image toggleBG;

    [SerializeField]
    private RectTransform toggleHandle;

    private Vector3 toggleHandleOffPos;

    private Coroutine toggleCoroutine;
    public Coroutine ToggleCoroutine
    {
        get { return toggleCoroutine; }
        set { return; }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InitializeToggle(bool _isOn)
    {
        // Toggle Attributes
        Toggle toggleCompo = GetComponent<Toggle>();
        toggleCompo.isOn = _isOn;
        toggleCompo.onValueChanged.AddListener(OnToggleValueChanged);

        // Color
        enabledBGColor = new Vector3(enabledBackgroundColor.r, enabledBackgroundColor.g, enabledBackgroundColor.b);
        disabledBGColor = new Vector3(disabledBackgroundColor.r, disabledBackgroundColor.g, disabledBackgroundColor.b);

        // Position
        float toggleHandleOffPosX = Mathf.Min((-1f) * toggleHandle.localPosition.x, toggleHandle.localPosition.x);
        toggleHandleOffPos = new Vector3(toggleHandleOffPosX, toggleHandle.localPosition.y, toggleHandle.localPosition.z);

        if (_isOn)
        {
            toggleBG.color = enabledBackgroundColor;
            toggleHandle.localPosition = new Vector3((-1f) * toggleHandleOffPos.x, toggleHandleOffPos.y, toggleHandleOffPos.z);
        }
        else
        {
            toggleBG.color = disabledBackgroundColor;
            toggleHandle.localPosition = toggleHandleOffPos;
        }
    }

    public void OnToggleValueChanged(bool _isOn)
    {
        Debug.Log("[LiveSessionManager]: Toggle is on: " + _isOn);              // isOn already changed when this method is invoked

        if (toggleCoroutine != null)
        {
            Toggle toggleCompo = GetComponent<Toggle>();
            toggleCompo.onValueChanged.RemoveListener(OnToggleValueChanged);
            toggleCompo.isOn = !toggleCompo.isOn;
            toggleCompo.onValueChanged.AddListener(OnToggleValueChanged);       // Listener is temporarily removed to avoid infinite loop
        }
        else
        {
            toggleCoroutine = StartCoroutine(ToggleBreakTime(_isOn));
        }
    }

    IEnumerator ToggleBreakTime(bool _enabled)
    {
        float timeElapsed = 0f;
        float beginTime = toggleAnimCurve.keys[0].time;
        float endTime = toggleAnimCurve.keys[toggleAnimCurve.length - 1].time;
        float curveTime, curveValue;
        Vector3 lerpColor;

        while (timeElapsed < toggleDuration)
        {
            curveTime = Mathf.Lerp(beginTime, endTime, timeElapsed / toggleDuration);
            curveValue = toggleAnimCurve.Evaluate(curveTime);

            if (_enabled)
            {
                lerpColor = Vector3.Lerp(disabledBGColor, enabledBGColor, curveTime);
                toggleBG.color = new Color(lerpColor.x, lerpColor.y, lerpColor.z);              // Color, alpha is defaulted to 1
                toggleHandle.localPosition = new Vector3(Mathf.Lerp(toggleHandleOffPos.x, -1f * toggleHandleOffPos.x, curveValue),
                                                                    toggleHandleOffPos.y,
                                                                    toggleHandleOffPos.z);  // Position
            }
            else
            {
                lerpColor = Vector3.Lerp(enabledBGColor, disabledBGColor, curveTime);
                toggleBG.color = new Color(lerpColor.x, lerpColor.y, lerpColor.z);
                toggleHandle.localPosition = new Vector3(Mathf.Lerp(-1f * toggleHandleOffPos.x, toggleHandleOffPos.x, curveValue),
                                                                    toggleHandleOffPos.y,
                                                                    toggleHandleOffPos.z);
            }

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        if (_enabled)
        {
            toggleBG.color = enabledBackgroundColor;
            toggleHandle.localPosition = new Vector3(-1f * toggleHandleOffPos.x, toggleHandleOffPos.y, toggleHandleOffPos.z);
            Debug.Log("[LiveSessionManager]: Break time enabled.");
        }
        else
        {
            toggleBG.color = disabledBackgroundColor;
            toggleHandle.localPosition = toggleHandleOffPos;
            Debug.Log("[LiveSessionManager]: Break time disabled.");
        }

        toggleCoroutine = null;
    }

}   // End of class
