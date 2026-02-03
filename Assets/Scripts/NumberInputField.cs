using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using TMPro;
using UnityEngine.SearchService;

public class NumberInputField : MonoBehaviour
{
    [SerializeField]
    int max;

    [SerializeField]
    int min;

    [SerializeField]
    int modifyFactor;

    [SerializeField]
    int value;
    public int Value
    {
        get { return value; }
        set { this.value = value; }
    }

    Coroutine iFShakeCoroutine;

    TMP_InputField inputField;

    [SerializeField]
    AnimationCurve iFShakeAnimCurve;

    [SerializeField, Range(0.1f, 2f)]
    float iFShakeDuration;

    [SerializeField]
    float iFShakeSpeed;

    Vector3 initialPos;


    #region Mono

    private void Awake()
    {
        
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    #endregion


    #region Methods

    public void InitializeInputField(int _defaultValue)
    {
        inputField = GetComponentInChildren<TMP_InputField>();
        inputField.onValueChanged.AddListener(OnInputChanged);

        iFShakeCoroutine = null;
        initialPos = inputField.transform.localPosition;

        value = _defaultValue;
        inputField.text = value.ToString();
    }

    string FilterToNumbers(string _input)
    {
        if (_input == "") { return "0"; }

        return Regex.Replace(_input, "[^0-9]", "");
    }

    void OnInputChanged(string _input)
    {
        int inputValue = int.Parse(FilterToNumbers(_input));
        if (inputValue > max || inputValue < min)
        {
            if (iFShakeCoroutine != null)
            {
                StopCoroutine(iFShakeCoroutine);
            }

            iFShakeCoroutine = StartCoroutine(IFShake(inputValue > max));
        }

        value = (int)Mathf.Clamp(inputValue, min, max);
        inputField.onValueChanged.RemoveListener(OnInputChanged);
        inputField.text = value.ToString();
        inputField.onValueChanged.AddListener(OnInputChanged);
    }

    IEnumerator IFShake(bool _exceedMax)
    {
        float timeElapsed = 0f;
        float beginTime = iFShakeAnimCurve.keys[0].time;
        float endTime = iFShakeAnimCurve.keys[iFShakeAnimCurve.length - 1].time;
        float curveTime, curveValue;

        while (timeElapsed < iFShakeDuration)
        {
            curveTime = Mathf.Lerp(beginTime, endTime, timeElapsed / iFShakeDuration);
            curveValue = iFShakeAnimCurve.Evaluate(curveTime);

            if (_exceedMax)
            {
                inputField.transform.localPosition = new Vector3(initialPos.x + curveValue * iFShakeSpeed, initialPos.y, initialPos.z);
            }
            else
            {
                inputField.transform.localPosition = new Vector3(initialPos.x - curveValue * iFShakeSpeed, initialPos.y, initialPos.z);
            }

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        inputField.transform.localPosition = initialPos;
    }

    // Used by the button
    public void DecreaseValue()
    {
        value -= modifyFactor;
        inputField.text = value.ToString();
    }

    // Used by the button
    public void IncreaseValue()
    {
        value += modifyFactor;
        inputField.text = value.ToString();
    }

    #endregion

}   // End of class
