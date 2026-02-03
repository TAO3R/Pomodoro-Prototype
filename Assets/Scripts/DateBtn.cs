using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DateBtn : MonoBehaviour
{
    /*
     * DateBtn
     * |-- InnerFrameMask
     *     |-- OuterFrameColor
     * |-- FillMask
     *     |-- InnerFrameColor
     * |-- FillColor
     * |-- Text (TMP)
     */

    private StatisticPanel calendarScript;
    private bool pointerHover;

    private void Awake()
    {
        calendarScript = GetComponentInParent<StatisticPanel>();
        pointerHover = false;
    }

    #region Methods

    public void OnPointerEnter()
    {
        // Debug.Log("Pointer entered.");
        pointerHover = true;
        
        if (transform == calendarScript.SelectedDateBtnTrans)           
        {
            calendarScript.SetBtnColor(transform, calendarScript.OuterFrameHoverColorSelected);         // Selected
        }
        else if (transform == calendarScript.HighlightedDateBtnTrans)
        {
            calendarScript.SetBtnColor(transform, calendarScript.OuterFrameHighlightedHoverColor);      // Highlighted only
        }
        else
        {
            calendarScript.SetBtnColor(transform, calendarScript.OuterFrameHoverColorUnselected);       // Not selected nor highlighted
        }
    }

    public void OnPointerExit()
    {
        // Debug.Log("Pointer exited.");
        pointerHover = false;
        
        if (transform == calendarScript.SelectedDateBtnTrans)
        {
            calendarScript.SetBtnColor(transform, calendarScript.OuterFrameColorSelected);          // Selected
        }
        else if (transform == calendarScript.HighlightedDateBtnTrans)
        {
            calendarScript.SetBtnColor(transform, calendarScript.OuterFrameHighlightedColor);       // Highlighted only
        }
        else
        {
            calendarScript.SetBtnColor(transform, calendarScript.OuterFrameColorUnselected);        // Not selected nor highlighted    
        }
    }

    public void OnPointerDown()
    {
        // Debug.Log("Pointer pressed down.");
        
        if (transform == calendarScript.SelectedDateBtnTrans)
        {
            calendarScript.SetBtnColor(transform, calendarScript.OuterFramePressedColorSelected);       // Selected
        }
        else if (transform == calendarScript.HighlightedDateBtnTrans)
        {
            calendarScript.SetBtnColor(transform, calendarScript.OuterFrameHighlightedPressedColor);    //  Highlighted only
        }
        else
        {
            calendarScript.SetBtnColor(transform, calendarScript.OuterFramePressedColorUnselected);     //  Not selected nor highlighted
        }
    }

    public void OnPointerUp()
    {
        // Debug.Log("Pointer lifted up.");
        if (!pointerHover) { return; }      // In case the pointer is not on top of the button when lifted up

        if (transform == calendarScript.SelectedDateBtnTrans && transform == calendarScript.HighlightedDateBtnTrans)
        {
            // Before click, selected and highlighted
            // After click, only highlighted but not selected

            calendarScript.SelectedDateBtnTrans = null;                                         // Di-select
            calendarScript.SetBtnColor(transform,
                                       calendarScript.OuterFrameHighlightedHoverColor,
                                       calendarScript.InnerFrameHighlightedColorUnselected);    // Set color
        }
        else if (transform == calendarScript.SelectedDateBtnTrans)
        {
            // Before click, selected but not highlighted
            // After click, not selected nor highlighted

            calendarScript.SelectedDateBtnTrans = null;                                 // Di-select
            calendarScript.SetBtnColor(transform,
                                       calendarScript.OuterFrameHoverColorUnselected,
                                       calendarScript.InnerFrameColor);                 // Set color
        }
        else if (transform == calendarScript.HighlightedDateBtnTrans)
        {
            // Before click, highlighted but not selected
            // After click, highlighted as well as selected

            if (calendarScript.SelectedDateBtnTrans != null)                                    // Could exist a date that has been selected
            {
                calendarScript.SetBtnColor(calendarScript.SelectedDateBtnTrans,
                                           calendarScript.OuterFrameColorUnselected,
                                           calendarScript.InnerFrameColor);                     // Di-select the previous selected btn
            }

            calendarScript.SelectedDateBtnTrans = transform;                                    // Select this btn
            calendarScript.SetBtnColor(transform,
                                       calendarScript.OuterFrameHighlightedHoverColor,
                                       calendarScript.InnerFrameHighlightedColorSelected);      // Set color
        }
        else
        {
            // Before click, not selected nor highlighted.
            // After click, becomes selected
            if (calendarScript.SelectedDateBtnTrans != null)
            {
                if (calendarScript.HighlightedDateBtnTrans == calendarScript.SelectedDateBtnTrans)      // Could exist a date that has been highlighted and selected
                {
                    calendarScript.SetBtnColor(calendarScript.SelectedDateBtnTrans,                        
                                               calendarScript.OuterFrameHighlightedColor,
                                               calendarScript.InnerFrameHighlightedColorUnselected);    // Di-select the previous selected btn, keep it highlighted 
                }
                else
                {
                    calendarScript.SetBtnColor(calendarScript.SelectedDateBtnTrans,
                                               calendarScript.OuterFrameColorUnselected,
                                               calendarScript.InnerFrameColor);                         // Di-select the previous selected btn
                }
            }

            calendarScript.SelectedDateBtnTrans = transform;                                            // Select this btn
            calendarScript.SetBtnColor(transform,
                                       calendarScript.OuterFrameHoverColorSelected,
                                       calendarScript.InnerFrameColor);                                 // Set color
        }
    }

    #endregion

}   // End of class
