using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;
using System;
using TMPro;
using UnityEditor.ShaderGraph.Internal;

// This script should be attached to SceneManager game object
public class SceneManager : MonoBehaviour
{
    #region Window Info Variables

    [SerializeField]
    private float windowWidth, windowHeight;    // Window size
    public float WindowWidth
    {
        get { return windowWidth; }
        set { windowWidth = value; }
    }
    public float WindowHeight
    {
        get { return windowHeight; }
        set { windowHeight = value; }
    }

    [SerializeField]
    private float windowX, windowY;             // Window position
    public float WindowX
    {
        get { return windowX; }
        set { windowX = value; }
    }
    public float WindowY
    {
        get { return windowY; }
        set { windowY = value; }
    }

    [SerializeField]
    private float windowLastFramePosX, windowLastFramePosY;
    public float WindowLastFramePosX
    {
        get { return windowLastFramePosX; }
        set { windowLastFramePosX = value; }
    }
    public float WindowLastFramePosY
    {
        get { return windowLastFramePosY; }
        set { windowLastFramePosY = value; }
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct Rect
    {
        public int left, top, right, bottom;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();
    
    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hWnd, ref Rect lpRect);

    private Rect lastRect;

    #endregion


    #region Variables

    [SerializeField]
    private TextMeshProUGUI windowInfo;

    [SerializeField]
    private GameObject arrow;

    [SerializeField]
    private GameObject profilerPanel;

    [SerializeField]
    private GameObject staticticPanel;

    #endregion


    #region MonoBehavior Callbacks

    // Start is called before the first frame update
    void Start()
    {
        GetWindowInfo();
        DisplayWindowInfo();
    }

    // Update is called once per frame
    void Update()
    {
        GetWindowInfo();
        DisplayWindowInfo();
        if (windowX != windowLastFramePosX || windowY != windowLastFramePosY)
        {
            UpdateArrowRot();
        }
    }

    #endregion


    #region Methods

    void GetWindowInfo()
    {
        windowWidth = Screen.width;
        windowHeight = Screen.height;

        IntPtr hWnd = GetForegroundWindow();
        Rect windowRect = new Rect();
        if (GetWindowRect(hWnd, ref windowRect))
        {
            windowLastFramePosX = windowX;
            windowLastFramePosY = windowY;
            
            windowX = (windowRect.left + windowRect.right) / 2;
            windowY = (windowRect.top + windowRect.bottom) / 2;
        }
        else
        {
            Debug.LogError("Unable to get window position");
        }
    }

    void DisplayWindowInfo()
    {
        SceneManager smScript = GetComponent<SceneManager>();

        windowInfo.text = "Width: " + smScript.WindowWidth.ToString() + ", Height: " + smScript.WindowHeight.ToString();
        windowInfo.text += "\n" + "X: " + smScript.WindowX.ToString() + ", Y: " + smScript.WindowY.ToString();
    }

    void UpdateArrowRot()
    {
        Vector2 dir = new Vector2(windowX - windowLastFramePosX, windowY - windowLastFramePosY).normalized;
        arrow.transform.rotation = Quaternion.Euler(arrow.transform.rotation.x,
                                                    arrow.transform.rotation.y,
                                                    Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg * -1);
    }

    public void ToggleProfilerDisplay()
    {
        profilerPanel.SetActive(!profilerPanel.activeSelf);
    }

    public void ToggleStatisticDisplay()
    {
        staticticPanel.SetActive(!staticticPanel.activeSelf);
    }

    public void QuitApp()
    {
        Application.Quit();
    }

    #endregion

}   // End of class
