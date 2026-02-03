using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.CompilerServices;
using Unity.Mathematics;
using UnityEditor.ShaderGraph;
using UnityEditor.ShaderGraph.Drawing;
using UnityEngine;
using UnityEngine.UI;
using System.Globalization;

// This script should be attached to Scene/Canvas/StatisticPanel/Calendar game object
public class StatisticPanel : MonoBehaviour
{
    #region Time & Date Variables
    [Header("Time & Date")]

    [SerializeField]
    private TextMeshProUGUI curTimeText;

    [SerializeField]
    private TextMeshProUGUI curDateText;

    #endregion


    #region Calendar Variables
    [Header("Calendar")]

    [SerializeField]
    private Transform calendarPanel;

    private Transform selectedDateBtnTrans;
    public Transform SelectedDateBtnTrans
    {
        get { return selectedDateBtnTrans; }
        set { selectedDateBtnTrans = value; }
    }

    private Transform highlightedDateBtnTrans;
    public Transform HighlightedDateBtnTrans
    {
        get { return highlightedDateBtnTrans; }
        set { highlightedDateBtnTrans = value; }
    }

    [SerializeField]
    private int lastOpenedYear, lastOpenedMonth;

    [SerializeField]
    private TextMeshProUGUI calendarInfoText;

    #endregion


    #region Frame Color Variables

    [SerializeField]
    Color outerFrameColorUnselected;
    public Color OuterFrameColorUnselected
    {
        get { return outerFrameColorUnselected; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    [SerializeField]
    Color outerFrameHoverColorUnselected;
    public Color OuterFrameHoverColorUnselected
    {
        get { return outerFrameHoverColorUnselected; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    [SerializeField]
    Color outerFramePressedColorUnselected;
    public Color OuterFramePressedColorUnselected
    {
        get { return outerFramePressedColorUnselected; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    [SerializeField]
    Color outerFrameColorSelected;
    public Color OuterFrameColorSelected
    {
        get { return outerFrameColorSelected; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    [SerializeField]
    Color outerFrameHoverColorSelected;
    public Color OuterFrameHoverColorSelected
    {
        get { return outerFrameHoverColorSelected; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    [SerializeField]
    Color outerFramePressedColorSelected;
    public Color OuterFramePressedColorSelected
    {
        get { return outerFramePressedColorSelected; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    [SerializeField]
    Color outerFrameHighlightedColor;
    public Color OuterFrameHighlightedColor
    {
        get { return outerFrameHighlightedColor; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    [SerializeField]
    Color outerFrameHighlightedHoverColor;
    public Color OuterFrameHighlightedHoverColor
    {
        get { return outerFrameHighlightedHoverColor; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    [SerializeField]
    Color outerFrameHighlightedPressedColor;
    public Color OuterFrameHighlightedPressedColor
    {
        get { return outerFrameHighlightedPressedColor; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    [SerializeField]
    Color innerFrameColor;
    public Color InnerFrameColor
    {
        get { return innerFrameColor; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    [SerializeField]
    Color innerFrameHighlightedColorUnselected;
    public Color InnerFrameHighlightedColorUnselected
    {
        get { return innerFrameHighlightedColorUnselected; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    [SerializeField]
    Color innerFrameHighlightedColorSelected;
    public Color InnerFrameHighlightedColorSelected
    {
        get { return innerFrameHighlightedColorSelected; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    [SerializeField]
    Color fillColor;
    public Color FillColor
    {
        get { return fillColor; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    [SerializeField]
    Color fillColorHighlighted;
    public Color FillColorHighlighted
    {
        get { return fillColorHighlighted; }
        set { Debug.LogWarning("Color can only be changed through the inspector."); }
    }

    #endregion


    #region MonoBehavior Callbacks

    private void Awake()
    {
        // To prevent error when OnEnable() gets called for the first time
        InitializeCalendarVariables();
    }

    private void OnEnable()
    {
        ConstructCalendar(lastOpenedYear, lastOpenedMonth);
    }

    private void Start()
    {
        /*
         * Debug.Log("[Calendar] DateTime.Now: " + DateTime.Now);                      // 2024/7/11 10:42:02
         * Debug.Log("[Calendar] DateTime.Now.Day: " + DateTime.Now.Day);              // 11
         * Debug.Log("[Calendar] DateTime.Now.Date: " + DateTime.Now.Date);            // 2024/7/11 0:00:00
         * Debug.Log("[Calendar] DateTime.Now.DayOfWeek: " + DateTime.Now.DayOfWeek);  // Thursday
         */

        ConstructCalendar(DateTime.Now.Year, DateTime.Now.Month);
    }

    private void Update()
    {
        UpdateCurTimeDateText();
    }

    #endregion


    #region Time & Date Methods
    
    void UpdateCurTimeDateText()
    {
        CultureInfo englishCulture = CultureInfo.GetCultureInfo("en-US");

        DateTime dateTime = DateTime.Now;
        curTimeText.SetText(dateTime.ToString("HH:mm:ss", englishCulture));
        curDateText.SetText(dateTime.ToString("dddd, MMMM d, yyyy", englishCulture));
    }

    #endregion


    #region Calendar Methods

    void InitializeCalendarVariables()
    {
        lastOpenedYear = DateTime.Now.Year;
        lastOpenedMonth = DateTime.Now.Month;

        selectedDateBtnTrans = null;        // No date is selected at first
        highlightedDateBtnTrans = null;     // No date is highlighted at first
    }

    void ConstructCalendar(int _year, int _month)
    {
        DateTime firstDayOfMonth = new DateTime(_year, _month, 1);  // First day of the month

        DayOfWeek firstDayOfWeek = firstDayOfMonth.DayOfWeek;       // Day of the week for the first day of the month

        int daysInMonth = DateTime.DaysInMonth(_year, _month);      // Number of days in the month
        
        // Initialize date buttons
        for (int i = 0; i < 42; i++)    // One month can take up to 6 lines to display in a calendar, hence 6 * 7 = 42
        {
            int date = i - (int)firstDayOfWeek + 1;
            if (date > 0 && date <= daysInMonth)
            {
                Transform _dateBtnTrans = calendarPanel.GetChild(i);
                _dateBtnTrans.gameObject.SetActive(true);                                           // Enable the button in case it was disabled in the last calendar display
                _dateBtnTrans.GetComponentInChildren<TextMeshProUGUI>().text = date.ToString();     // Set date text
                SetBtnColor(_dateBtnTrans,
                            OuterFrameColorUnselected,
                            InnerFrameColor,
                            fillColor);                                                             // Set btn color
            }
            else
            {
                calendarPanel.GetChild(i).gameObject.SetActive(false);
            }
        }

        if (_year == DateTime.Now.Year && _month == DateTime.Now.Month)                                     // Today appears in the currrent display, thus highlight
        {
            Debug.Log("Today is included in the current calendar display.");

            HighlightedDateBtnTrans = calendarPanel.GetChild((int)firstDayOfWeek + DateTime.Now.Day - 1);   // Record highlighted date button transform
            SetBtnColor(highlightedDateBtnTrans,
                        outerFrameHighlightedColor,
                        innerFrameHighlightedColorUnselected,
                        fillColorHighlighted);                                                              // Set btn color
        }
        else
        {
            Debug.Log("Today is not included in the current calendar display.");
            
            highlightedDateBtnTrans = null;     // // Reset highlighted date button transform
        }

        lastOpenedYear = _year;
        lastOpenedMonth = _month;   // Record info for next open

        calendarInfoText.SetText(new DateTime(_year, _month, 1).ToString("yyyy MMMM", CultureInfo.GetCultureInfo("en-US")));    // Update calendar info text
    }

    /*
     * DateBtn
     * |-- InnerFrameMask
     *     |-- OuterFrameColor
     * |-- FillMask
     *     |-- InnerFrameColor
     * |-- FillColor
     * |-- Text (TMP)
     */

    public void SetBtnColor(Transform _colorBtnTrans, Color _outerFrame)
    {
        _colorBtnTrans.GetChild(0).GetChild(0).GetComponent<CutoutMaskUI>().color = _outerFrame;
    }

    public void SetBtnColor(Transform _colorBtnTrans, Color _outerFrame, Color _innerFrame)
    {
        _colorBtnTrans.GetChild(0).GetChild(0).GetComponent<CutoutMaskUI>().color = _outerFrame;
        _colorBtnTrans.GetChild(1).GetChild(0).GetComponent<CutoutMaskUI>().color = _innerFrame;
    }

    public void SetBtnColor(Transform _colorBtnTrans, Color _outerFrame, Color _innerFrame, Color _fill)
    {
        _colorBtnTrans.GetChild(0).GetChild(0).GetComponent<CutoutMaskUI>().color = _outerFrame;
        _colorBtnTrans.GetChild(1).GetChild(0).GetComponent<CutoutMaskUI>().color = _innerFrame;
        _colorBtnTrans.GetChild(2).GetComponent<Image>().color = _fill;
    }

    // Used by the button
    public void ConstructCalendarPrevMonth()
    {
        if (lastOpenedMonth == 1)
        {
            ConstructCalendar(lastOpenedYear - 1, 12);
        }
        else
        {
            ConstructCalendar(lastOpenedYear, lastOpenedMonth - 1);
        }
    }

    // Used by the button
    public void ConstructCalendarNextMonth()
    {
        if (lastOpenedMonth == 12)
        {
            ConstructCalendar(lastOpenedYear + 1, 1);
        }
        else
        {
            ConstructCalendar(lastOpenedYear, lastOpenedMonth + 1);
        }
    }

    #endregion


    #region SessionInfo Methods



    #endregion

}   // End of class
