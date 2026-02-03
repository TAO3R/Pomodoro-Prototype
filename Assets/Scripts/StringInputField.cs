using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

public class StringInputField : MonoBehaviour
{
    private TMP_InputField iF;

    [SerializeField, Range(12, 20)]
    private int maxCharacters;

    [SerializeField]
    private string content;
    public string Content
    {
        get { return content; }
        set { content = value; }
    }

    [SerializeField]
    private string defaultContent;

    private Vector3 initialPos;

    private Coroutine iFShakeCoroutine;

    [SerializeField]
    private AnimationCurve iFShakeAnimCurve;

    [SerializeField, Range(0.1f, 2f)]
    float iFShakeDuration;

    [SerializeField, Range(1f, 50f)]
    float iFShakeSpeed;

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

    public void InitializeInputField(string _content)
    {
        iF = GetComponent<TMP_InputField>();
        initialPos = iF.transform.localPosition;
        iFShakeCoroutine = null;

        iF.text = "";
        iF.onValueChanged.AddListener(OnInputChanged);
        defaultContent = _content;
        content = defaultContent;
    }

    void OnInputChanged(string _input)
    {
        iF.onValueChanged.RemoveListener(OnInputChanged);
        iF.text = FilterToEnglish(_input);
        iF.onValueChanged.AddListener(OnInputChanged);

        content = (iF.text == "") ? defaultContent : iF.text;
    }

    string FilterToEnglish(string _input)
    {
        string filtered = Regex.Replace(_input, "[^a-zA-Z0-9 !\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~]", "");

        if (filtered.Length > maxCharacters)
        {
            if (iFShakeCoroutine != null)
            {
                StopCoroutine(iFShakeCoroutine);
            }
            iF.transform.localPosition = initialPos;
            iFShakeCoroutine = StartCoroutine(IFShake());

            return filtered.Substring(0, maxCharacters);
        }

        return filtered;
    }

    IEnumerator IFShake()
    {
        float timeElapsed = 0f;
        float beginTime = iFShakeAnimCurve.keys[0].time;
        float endTime = iFShakeAnimCurve.keys[iFShakeAnimCurve.length - 1].time;
        float curveTime, curveValue;
        while (timeElapsed / iFShakeDuration < 1)
        {
            curveTime = Mathf.Lerp(beginTime, endTime, timeElapsed / iFShakeDuration);
            curveValue = iFShakeAnimCurve.Evaluate(curveTime);

            iF.transform.GetComponent<RectTransform>().localPosition = new Vector3(initialPos.x + curveValue * iFShakeSpeed, initialPos.y, initialPos.z);

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        iF.transform.GetComponent<RectTransform>().localPosition = initialPos;
    }

}   // End of class
