using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine.Rendering;
using UnityEngine.Windows;
using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unity.VisualScripting;

public class LiveSessionManager : MonoBehaviour
{
    #region Panel
    [Header("Panel")]

    [SerializeField]
    private GameObject sessionSetupPanel;

    [SerializeField]
    private RectTransform[] settingPanels;

    [SerializeField]
    private AnimationCurve panelMoveSmooth, panelMoveBounce, panelMoveAscend, panelMoveDescend;

    [SerializeField]
    private float panelMoveDuration;

    private float panelPadding;

    #endregion


    #region Toggle
    [Header("Toggle Global Settings")]

    [SerializeField]
    private AnimationCurve toggleMoveAnimCurve;

    [SerializeField]
    private Color disabledBackgroundColor;
    private Vector3 disabledBGColor;

    [SerializeField]
    private Color enabledBackgroundColor;
    private Vector3 enabledBGColor;

    [SerializeField, Range(0.1f, 2f)]
    private float toggleMoveDuration;

    private Vector3 toggleHandleOffPos;

    [SerializeField]
    private Image breakTimeToggleBG, longBreakToggleBG;

    [SerializeField]
    private RectTransform breakTimeToggleHandle, longBreakToggleHandle;

    private Coroutine toggleBreakTimeCoroutine, toggleLongBreakCoroutine;

    #endregion


    #region Session Settings
    [Header("Session Settings")]

    [SerializeField]
    private StringInputField sessionName;
    [SerializeField]
    private NumberInputField sessionDuration;
    [SerializeField]
    private NumberInputField breakTimeDuration;
    [SerializeField]
    private NumberInputField longBreakFrequency;
    [SerializeField]
    private NumberInputField longBreakDuration;
    [SerializeField]
    private Toggle breakTimeToggle;
    [SerializeField]
    private Toggle longBreakToggle;

    #endregion


    #region Default Settings
    [Header("Settings By Default")]

    [SerializeField]
    private string defaultSessionName;

    [SerializeField]
    private int sessionDurationByDefault;

    [SerializeField]
    private int breakTimeDurationByDefault;

    [SerializeField]
    private int longBreakFrequencyByDefault;

    [SerializeField]
    private int longBreakDurationByDefault;

    [SerializeField]
    private bool breakTimeEnabledByDefault;

    [SerializeField]
    private bool longBreakEnabledByDefault;

    #endregion


    #region MonoBehavior Callbacks

    private void Awake()
    {
        // Panel
        panelPadding = settingPanels[1].localPosition.x - settingPanels[0].localPosition.x - settingPanels[0].rect.width;

        // Input fields
        sessionName.Content = defaultSessionName;
        sessionDuration.Value = sessionDurationByDefault;
        breakTimeDuration.Value = breakTimeDurationByDefault;
        longBreakFrequency.Value = longBreakFrequencyByDefault;
        longBreakDuration.Value = longBreakDurationByDefault;

        // Toggles
        GetToggleBGColorVec();
        GetToggleHandleOffPos();
        breakTimeToggle.isOn = breakTimeEnabledByDefault;
        longBreakToggle.isOn = longBreakEnabledByDefault;
    }

    private void OnEnable()
    {
        // Panel
        InitializeSettingsPos(breakTimeToggle.isOn, longBreakToggle.isOn, panelPadding);

        // Input fields
        sessionName.InitializeInputField(sessionName.Content);
        sessionDuration.InitializeInputField(sessionDuration.Value);
        breakTimeDuration.InitializeInputField(breakTimeDuration.Value);
        longBreakFrequency.InitializeInputField(longBreakFrequency.Value);
        longBreakDuration.InitializeInputField(longBreakDuration.Value);

        // Toggles
        InitializeToggle(breakTimeToggle.isOn, longBreakToggle.isOn);
    }

    #endregion


    #region Methods

    // Initialize position of three setting panels
    void InitializeSettingsPos(bool _enableBreakTime, bool _enableLongBreak, float _padding)
    {
        if (_enableBreakTime && _enableLongBreak)
        {
            foreach (RectTransform i in settingPanels)
            {
                i.GetComponent<CanvasGroup>().alpha = 1;
                i.GetComponent<CanvasGroup>().blocksRaycasts = true;
            }

            settingPanels[0].localPosition = new Vector3((-1f) * (settingPanels[0].rect.width + _padding),
                                                         settingPanels[0].localPosition.y,
                                                         settingPanels[0].localPosition.z);
            settingPanels[1].localPosition = new Vector3(0,
                                                         settingPanels[1].localPosition.y,
                                                         settingPanels[1].localPosition.z);
            settingPanels[2].localPosition = new Vector3(settingPanels[0].rect.width + _padding,
                                                         settingPanels[0].localPosition.y,
                                                         settingPanels[0].localPosition.z);     // _padding being the distance between two adjacent panels
        }
        else if (_enableBreakTime)
        {
            settingPanels[0].GetComponent<CanvasGroup>().alpha = 1;
            settingPanels[0].GetComponent <CanvasGroup>().blocksRaycasts = true;
            settingPanels[1].GetComponent<CanvasGroup>().alpha = 1;
            settingPanels[1].GetComponent<CanvasGroup>().blocksRaycasts = true;
            settingPanels[2].GetComponent<CanvasGroup>().alpha = 0;
            settingPanels[2].GetComponent<CanvasGroup>().blocksRaycasts = false;

            settingPanels[0].localPosition = new Vector3((-1f) * (settingPanels[0].rect.width + _padding) / 2,
                                                         settingPanels[0].localPosition.y,
                                                         settingPanels[0].localPosition.z);
            settingPanels[1].localPosition = new Vector3((settingPanels[0].rect.width + _padding) / 2,
                                                         settingPanels[1].localPosition.y,
                                                         settingPanels[1].localPosition.z);
        }
        else
        {
            settingPanels[0].GetComponent<CanvasGroup>().alpha = 1;
            settingPanels[0].GetComponent<CanvasGroup>().blocksRaycasts = true;
            settingPanels[1].GetComponent<CanvasGroup>().alpha = 0;
            settingPanels[1].GetComponent<CanvasGroup>().blocksRaycasts = false;
            settingPanels[2].GetComponent<CanvasGroup>().alpha = 0;
            settingPanels[2].GetComponent<CanvasGroup>().blocksRaycasts = false;

            settingPanels[0].localPosition = new Vector3(0,
                                                         settingPanels[0].localPosition.y,
                                                         settingPanels[0].localPosition.z);
        }
    }

    // Helper method to move the panel
    IEnumerator MovePanel(RectTransform _panel, Vector3 _beginPos, Vector3 _endPos, float _beginAlpha, float _endAlpha, AnimationCurve _animCurve)
    {
        _panel.localPosition = _beginPos;
        _panel.GetComponent<CanvasGroup>().alpha = _beginAlpha;
        _panel.GetComponent<CanvasGroup>().blocksRaycasts = (_beginAlpha == 1f);
        
        float timeElapsed = 0f;
        float beginTime = _animCurve.keys[0].time;
        float endTime = _animCurve.keys[_animCurve.length - 1].time;
        float percentage, curveTime, curveValue;
        
        while (timeElapsed < panelMoveDuration)
        {
            percentage = timeElapsed / panelMoveDuration;
            curveTime = Mathf.Lerp(beginTime, endTime, percentage);
            curveValue = _animCurve.Evaluate(curveTime);

            _panel.localPosition = new Vector3(LerpUnbounded(_beginPos, _endPos, curveValue).x,
                                               _panel.localPosition.y,
                                               _panel.localPosition.z);
            _panel.GetComponent<CanvasGroup>().alpha = Mathf.Lerp(_beginAlpha, _endAlpha, percentage);
            
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        _panel.localPosition = _endPos;
        _panel.GetComponent<CanvasGroup>().alpha = _endAlpha;
        _panel.GetComponent<CanvasGroup>().blocksRaycasts = (_endAlpha == 1f);
    }

    // Used by the button
    public void ToggleSessionSetUpDisplay()
    {
        sessionSetupPanel.SetActive(!sessionSetupPanel.activeSelf);
    }

    public void ConfirmSessionSetUp()
    {

    }

    #endregion


    #region Toggle Methods

    // Get color disabled and enabled color in Vector3
    void GetToggleBGColorVec()
    {
        disabledBGColor = new Vector3(disabledBackgroundColor.r, disabledBackgroundColor.g, disabledBackgroundColor.b);
        enabledBGColor = new Vector3(enabledBackgroundColor.r, enabledBackgroundColor.g, enabledBackgroundColor.b);
    }

    // Get toggle handle localPosition when off
    void GetToggleHandleOffPos()
    {
        float toggleHandleOffPosX = Mathf.Min((-1f) * breakTimeToggleHandle.localPosition.x, breakTimeToggleHandle.localPosition.x);
        toggleHandleOffPos = new Vector3(toggleHandleOffPosX, breakTimeToggleHandle.localPosition.y, breakTimeToggleHandle.localPosition.z);
    }

    // Should be invoked after toggleHandleOffPos is calculated
    void SetToggle(Toggle _toggle, bool _isOn, Image _toggleBG, RectTransform _toggleHandle)
    {
        // Attribute
        _toggle.isOn = _isOn;

        // Color & Position
        if (_isOn)
        {
            _toggleBG.color = enabledBackgroundColor;
            _toggleHandle.localPosition = new Vector3((-1f) * toggleHandleOffPos.x, toggleHandleOffPos.y, toggleHandleOffPos.z);
        }
        else
        {
            _toggleBG.color = disabledBackgroundColor;
            _toggleHandle.localPosition = toggleHandleOffPos;
        }
    }

    // Set toggle value (On/Off), color, position, attach methods to listeners
    void InitializeToggle(bool _breakTimeIsOn, bool _longBreakIsOn)
    {
        SetToggle(breakTimeToggle, _breakTimeIsOn, breakTimeToggleBG, breakTimeToggleHandle);
        SetToggle(longBreakToggle, _longBreakIsOn, longBreakToggleBG, longBreakToggleHandle);
        
        // Listener
        breakTimeToggle.onValueChanged.AddListener(OnBreakTimeToggleValueChanged);
        longBreakToggle.onValueChanged.AddListener(OnLongBreakToggleValueChanged);
    }

    // Attached to listener of break time toggle
    public void OnBreakTimeToggleValueChanged(bool _isOn)
    {
        Debug.Log("[LiveSessionManager]: Break time toggle is on: " + _isOn);       // isOn already changed when this method is invoked

        if (toggleBreakTimeCoroutine != null || toggleLongBreakCoroutine != null)
        {
            breakTimeToggle.onValueChanged.RemoveListener(OnBreakTimeToggleValueChanged);
            breakTimeToggle.isOn = !breakTimeToggle.isOn;
            breakTimeToggle.onValueChanged.AddListener(OnBreakTimeToggleValueChanged);      // Listener is temporarily removed to avoid infinite loop
        }
        else
        {
            toggleBreakTimeCoroutine = StartCoroutine(ToggleBreakTime(_isOn));
        }
    }

    // Attached to listener of long break toggle
    public void OnLongBreakToggleValueChanged(bool _isOn)
    {
        Debug.Log("[LiveSessionManager]: Long break toggle is on: " + _isOn);       // isOn already changed when this method is invoked

        if (toggleBreakTimeCoroutine != null || toggleLongBreakCoroutine != null)
        {
            longBreakToggle.onValueChanged.RemoveListener(OnLongBreakToggleValueChanged);
            longBreakToggle.isOn = !breakTimeToggle.isOn;
            longBreakToggle.onValueChanged.AddListener(OnLongBreakToggleValueChanged);      // Listener is temporarily removed to avoid infinite loop
        }
        else
        {
            toggleLongBreakCoroutine = StartCoroutine(ToggleLongBreak(_isOn));
        }
    }

    // Helper function to process toggle handle move logic
    IEnumerator MoveToggleHandle(Toggle _toggle, bool _isOn, Image _toggleBG, RectTransform _toggleHandle)
    {
        float timeElapsed = 0f;
        float beginTime = toggleMoveAnimCurve.keys[0].time;
        float endTime = toggleMoveAnimCurve.keys[toggleMoveAnimCurve.length - 1].time;
        float curveTime, curveValue;
        Vector3 lerpColor;

        while (timeElapsed < toggleMoveDuration)
        {
            curveTime = Mathf.Lerp(beginTime, endTime, timeElapsed / toggleMoveDuration);
            curveValue = toggleMoveAnimCurve.Evaluate(curveTime);

            if (_isOn)
            {
                lerpColor = Vector3.Lerp(disabledBGColor, enabledBGColor, curveTime);
                _toggleBG.color = new Color(lerpColor.x, lerpColor.y, lerpColor.z);     // Color, alpha is defaulted to 1
                _toggleHandle.localPosition = new Vector3(Mathf.Lerp(toggleHandleOffPos.x, -1f * toggleHandleOffPos.x, curveValue),
                                                          toggleHandleOffPos.y,
                                                          toggleHandleOffPos.z);        // Position
            }
            else
            {
                lerpColor = Vector3.Lerp(enabledBGColor, disabledBGColor, curveTime);
                _toggleBG.color = new Color(lerpColor.x, lerpColor.y, lerpColor.z);
                _toggleHandle.localPosition = new Vector3(Mathf.Lerp(-1f * toggleHandleOffPos.x, toggleHandleOffPos.x, curveValue),
                                                          toggleHandleOffPos.y,
                                                          toggleHandleOffPos.z);
            }
            
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        SetToggle(_toggle, _isOn, _toggleBG, _toggleHandle);
    }

    // Invoked when toggle break time setting
    IEnumerator ToggleBreakTime(bool _isOn)
    {
        yield return MoveToggleHandle(breakTimeToggle, _isOn, breakTimeToggleBG, breakTimeToggleHandle);

        if (longBreakToggle.isOn)
        {
            if (_isOn)
            {
                StartCoroutine(MovePanel(settingPanels[0], settingPanels[0].localPosition, new Vector3((-1f) * (275 + 15) / 2, -132.5f, 0), 1f, 1f, panelMoveAscend));
                yield return StartCoroutine(MovePanel(settingPanels[1], new Vector3(275f, -132.5f, 0), new Vector3((275 + 15) / 2, -132.5f, 0), 0f, 1f, panelMoveAscend));
                
                StartCoroutine(MovePanel(settingPanels[0], settingPanels[0].localPosition, new Vector3(-275, -132.5f, 0), 1f, 1f, panelMoveDescend));
                StartCoroutine(MovePanel(settingPanels[1], settingPanels[1].localPosition, new Vector3(0, -132.5f, 0), 1f, 1f, panelMoveDescend));
                yield return StartCoroutine(MovePanel(settingPanels[2], new Vector3(7.5f + 260 + 15 + 130, -132.5f, 0), new Vector3(275, -132.5f, 0), 0f, 1f, panelMoveSmooth));
            }
            else
            {
                StartCoroutine(MovePanel(settingPanels[0], settingPanels[0].localPosition, new Vector3((-1f) * (275 + 15) / 2, -132.5f, 0), 1f, 1f, panelMoveAscend));
                StartCoroutine(MovePanel(settingPanels[1], settingPanels[1].localPosition, new Vector3((275 + 15) / 2, -132.5f, 0), 1f, 1f, panelMoveAscend));
                yield return StartCoroutine(MovePanel(settingPanels[2], settingPanels[2].localPosition, new Vector3(7.5f + 260f + 15f + 130f, -132.5f, 0), 1f, 0f, panelMoveBounce));

                StartCoroutine(MovePanel(settingPanels[0], settingPanels[0].localPosition, new Vector3(0, -132.5f, 0), 1f, 1f, panelMoveDescend));
                yield return StartCoroutine(MovePanel(settingPanels[1], settingPanels[1].localPosition, new Vector3(275, -132.5f, 0), 1f, 0f, panelMoveDescend));
            }
        }
        else
        {
            if (_isOn)
            {
                StartCoroutine(MovePanel(settingPanels[0], settingPanels[0].localPosition, new Vector3((-1f) * (275 + 15) / 2, -132.5f, 0), 1f, 1f, panelMoveBounce));
                yield return StartCoroutine(MovePanel(settingPanels[1], new Vector3(275f, -132.5f, 0), new Vector3((275 + 15) / 2, -132.5f, 0), 0f, 1f, panelMoveSmooth));
            }
            else
            {
                StartCoroutine(MovePanel(settingPanels[0], settingPanels[0].localPosition, new Vector3(0, -132.5f, 0), 1f, 1f, panelMoveSmooth));
                yield return StartCoroutine(MovePanel(settingPanels[1], new Vector3((275 + 15) / 2, -132.5f, 0), new Vector3(275f, -132.5f, 0), 1f, 0f, panelMoveBounce));
            }
        }

        toggleBreakTimeCoroutine = null;
    }

    // Invoked when toggle long break setting
    IEnumerator ToggleLongBreak(bool _isOn)
    {
        yield return MoveToggleHandle(longBreakToggle, _isOn, longBreakToggleBG, longBreakToggleHandle);

        if (_isOn)
        {
            StartCoroutine(MovePanel(settingPanels[0], settingPanels[0].localPosition, new Vector3(-275, -132.5f, 0), 1f, 1f, panelMoveBounce));
            StartCoroutine(MovePanel(settingPanels[1], settingPanels[1].localPosition, new Vector3(0, -132.5f, 0), 1f, 1f, panelMoveBounce));
            yield return StartCoroutine(MovePanel(settingPanels[2], new Vector3(7.5f + 260 + 15 + 130, -132.5f, 0), new Vector3(275, -132.5f, 0), 0f, 1f, panelMoveSmooth));
        }
        else
        {
            StartCoroutine(MovePanel(settingPanels[0], settingPanels[0].localPosition, new Vector3((-1f) * (275 + 15) / 2, -132.5f, 0), 1f, 1f, panelMoveSmooth));
            StartCoroutine(MovePanel(settingPanels[1], settingPanels[1].localPosition, new Vector3((275 + 15) / 2, -132.5f, 0), 1f, 1f, panelMoveSmooth));
            yield return StartCoroutine(MovePanel(settingPanels[2], settingPanels[2].localPosition, new Vector3(7.5f + 260f + 15f + 130f, -132.5f, 0), 1f, 0f, panelMoveBounce));
        }

        toggleLongBreakCoroutine = null;
    }

    // Helper function
    float LerpUnbounded(float _a, float _b, float _f)
    {
        return _a + (_b - _a) * _f;
    }

    // Helper function
    Vector3 LerpUnbounded(Vector3 _a, Vector3 _b, float _f)
    {
        return _a + (_b - _a) * _f;
    }

    #endregion

}   // End of class
