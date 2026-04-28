using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DialogGamingMenu : MonoBehaviour, UIHelper
{
    [Header("常规")]
    public GameObject 关卡提示Canvas;
    public GameObject pauseButton;//暂停键
    public GameObject speedButton;
    public GameObject speedKeyboard;

    public GameObject jiesuanWhite;
    public GameObject cardAreaUI;//卡槽ui1
    public GameObject cardAreaSun;//卡槽阳光区域
    public GameObject loseUI;//游戏失败UI
    public TextMeshProUGUI loseUITXT;
    public GameObject pauseUI;//暂停UI

    public GameObject dialogUICanvas;//对话框Canvas
    public GameObject dialogUI;//对话框
    public TextMeshProUGUI dialogText;//对话文字
    public TextMeshProUGUI dialogText2;//点击继续
    public TextMeshProUGUI skipTip;//快进提示
    public TextMeshProUGUI tishiText1;//关卡提示1
    public TextMeshProUGUI tishiText2;//关卡提示2
    public GameObject gaoshi;//关卡告示牌
    public GameObject zbhks;//准备好开始

    public TextMeshProUGUI sunPointText;
    public TextMeshProUGUI sunPointMaxText;

    [Header("尸如潮水")]
    public GameObject 扭曲程度UI;
    public TextMeshProUGUI 扭曲程度TXT;
    public float maxScoreSRCS;
    public static DialogGamingMenu Instance { get; private set; }
    public UIManager ui { get => UIManager.Instance; }
    public string GetName()
    {
        return "GamingMenu";
    }
    private void Start()
    {
        float 屏幕比例 = (float)((float)Screen.width / (float)Screen.height);
        if (SceneManager.GetActiveScene().name == "Game" || SceneManager.GetActiveScene().name == "Game_Infinite" || SceneManager.GetActiveScene().name == "Game_MultiPlayer")
        {
            关卡提示Canvas.GetComponent<CanvasScaler>().screenMatchMode = 屏幕比例 < 16f / 9f ? CanvasScaler.ScreenMatchMode.Shrink : CanvasScaler.ScreenMatchMode.Expand;
        }
    }
    private void Awake()
    {
        Instance = this;
        UIManager.registerUI(this);
    }
}
