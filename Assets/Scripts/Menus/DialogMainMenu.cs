using DG.Tweening;
using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DialogMainMenu : MonoBehaviour, UIHelper
{
    public static DialogMainMenu Instance { get; private set; }
    public UIManager ui { get => UIManager.Instance; }
    public GameObject menuNewCanvas;
    public GameObject menu2;
    public GameObject logo;
    public GameObject setCard;//卡牌设置
    public string GetName()
    {
        return "MainMenu";
    }
    private void Awake()
    {
        Instance = this;
        UIManager.registerUI(this);
    }
    private void Start()
    {
        float 屏幕比例 = (float)((float)Screen.width / (float)Screen.height);
        if (SceneManager.GetActiveScene().name == "GameMenu")
        {
            Time.timeScale = 1f;
            menuNewCanvas.GetComponent<CanvasScaler>().screenMatchMode = 屏幕比例 < 16f / 9f ? CanvasScaler.ScreenMatchMode.Shrink : CanvasScaler.ScreenMatchMode.Expand;
        }
        bool success = DialogSetName.Instance.checkName();
        if (success)
        {
            transitionToChoose();
        }
    }
    [Action("mainmenu")]
    public void transitionToChoose() // 返回主菜单
    {
        if (SceneManager.GetActiveScene().name != "GameMenu") return;
        DOVirtual.DelayedCall(0.5f, () =>
        {
            Sounds.rollin.play();
        });
        CardManager.Instance.stopSetCard();
        DialogSetName.Instance.setName.SetActive(false);
        UIManager.fadeOutAllChild(setCard);
        DOVirtual.DelayedCall(0.2f, () =>
        {
            UIManager.scaleIn(menu2);
            logo.transform.DOPath(new Vector3[] { new Vector3(6.6f, -5.8f, 29) }, 0.2f, PathType.CatmullRom).SetEase(Ease.OutQuad);
        });
    }
    [Action("PFW")]
    public void transitionToSetCard() // 打开 备战 菜单
    {
        if (SceneManager.GetActiveScene().name != "GameMenu") return;
        if (DataManager.Instance.data.cardCount < 8)
        {
            DialogWarning.Instance.notEnoughCard();
        }
        else
        {
            DialogPFW.Instance.setCardUiTemp = 0;
            DialogSetName.Instance.setName.SetActive(false);

            DialogPFW.Instance.setHomeNPCUI.SetActive(false);
            DialogPFW.Instance.setEmojiUI.SetActive(false);
            DialogPFW.Instance.setTowerEntityUI.SetActive(false);
            DialogPFW.Instance.setCardUI.SetActive(true);

            UIManager.scaleOut(menu2);
            logo.transform.DOPath(new Vector3[] { new Vector3(6.6f, 0, 29) }, 0.2f, PathType.CatmullRom).SetEase(Ease.OutQuad);
            DOVirtual.DelayedCall(0.2f, () =>
            {
                CardManager.Instance.setCard();
            });
        }
    }

    [Action("quit game")]
    public void close()//退出游戏
    {
        Application.Quit();
    }
    [Action("start SRCS")]
    /// <summary>
    /// 通过UI开始尸如潮水
    /// </summary>
    /// <param name="chapter"></param>
    /// <param name="level"></param>
    public void startSRCS()
    {
        DialogOpenLive.Instance.openLive();
    }
    /// <summary>
    /// 转换场景
    /// </summary>
    /// <param name="chapter"></param>
    /// <param name="level"></param>
    public void changeScene(string sceneName, int chapter, int level)
    {
        UIManager.fadeOutAllChild(setCard);
        DOVirtual.DelayedCall(0.2f, () =>
        {
            ImageManager.Instance.jiesuan.SetActive(true);
            ImageManager.Instance.jiesuan.GetComponent<UI_FadeInFadeOut>().UI_FadeIn_Event();
            DOVirtual.DelayedCall(5f, () =>
            {
                BridgeManager.Instance.chapter = chapter;
                BridgeManager.Instance.level = level;
                SceneManager.LoadScene(sceneName);
            });
        });
    }
    /// <summary>
    /// 转换场景
    /// </summary>
    /// <param name="chapter"></param>
    /// <param name="level"></param>
    public void changeScene(string sceneName, float speed, int chapter, int level)
    {
        UIManager.fadeOutAllChild(setCard);
        DOVirtual.DelayedCall(0.2f, () =>
        {
            ImageManager.Instance.jiesuan.SetActive(true);
            ImageManager.Instance.jiesuan.GetComponent<UI_FadeInFadeOut>().UI_FadeIn_Event();
            ImageManager.Instance.jiesuan.GetComponent<UI_FadeInFadeOut>().alphaSpeed = speed;
            DOVirtual.DelayedCall(7.5f / speed, () =>
            {
                BridgeManager.Instance.chapter = chapter;
                BridgeManager.Instance.level = level;
                SceneManager.LoadScene(sceneName);
            });
        });
    }
}
