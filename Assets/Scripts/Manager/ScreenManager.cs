using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScreenManager : MonoBehaviour
{
    public static ScreenManager Instance { get; private set; }
    [Header("需要适配的Canvas(共用场景)")]
    public GameObject walletCanvas;
    private void Awake()
    {
        Instance = this;
    }
    int lastWidth;
    int lastHeight;
    float updateScreenTimer;
    private void Start()
    {
        DataManager.Instance.loadPlayerData();
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        setFullScreen();
        float 屏幕比例 = (float)((float)Screen.width / (float)Screen.height);
        walletCanvas.GetComponent<CanvasScaler>().screenMatchMode = 屏幕比例 < 16f / 9f ? CanvasScaler.ScreenMatchMode.Shrink : CanvasScaler.ScreenMatchMode.Expand;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            DataManager.Instance.data.fullScreen = !DataManager.Instance.data.fullScreen;
            DataManager.Instance.savePlayerData();
            setFullScreen();
        }
        if(!Application.isMobilePlatform && !Application.isEditor) updateWidthAndHeight();
    }
    public void setFullScreen()
    {
        if (DataManager.Instance.data.fullScreen)
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }
        else
        {
            Screen.fullScreenMode = FullScreenMode.Windowed;
        }
    }
    private void updateWidthAndHeight()
    {
        updateScreenTimer += Time.deltaTime;
        if (updateScreenTimer >= 0.3f)
        {
            if (Screen.width != lastWidth)
            {
                Screen.SetResolution(Screen.width, (int)(Screen.width * (9f / 16f)), DataManager.Instance.data.fullScreen);

            }
            else if (Screen.height != lastHeight)
            {
                Screen.SetResolution((int)(Screen.height * (16f / 9f)), Screen.height, DataManager.Instance.data.fullScreen);
            }
            lastWidth = Screen.width;
            lastHeight = Screen.height;
            updateScreenTimer = 0;
        }
    }
}
