using Assets.Scripts.Utils;
using DG.Tweening;
using System;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class DialogSetName : MonoBehaviour, UIHelper
{
    public static DialogSetName Instance { get; private set; }
    public UIManager ui { get => UIManager.Instance; }
    public DialogMainMenu main { get => DialogMainMenu.Instance; }

    public GameObject setName;//新手取名
    public TextMeshProUGUI srk;//输入框名字txt
    public TextMeshProUGUI srk2;//输入框名字txt(没输)
    public string GetName()
    {
        return "SetName";
    }

    private void Awake()
    {
        Instance = this;
        UIManager.registerUI(this);
    }
    public bool checkName()
    {
        if (main.setCard != null) UIManager.fadeOutAllChild(main.setCard);
        if (DataManager.Instance == null) SceneManager.LoadScene("Loading");
        if (DataManager.Instance.data.playerName == "")
        {
            Sounds.paper.play();
            setName.SetActive(true);
            return false;
        }
        else
        {
            return true;
        }
    }
    [Action("confirm name")]
    /// <summary>
    /// 确认名字
    /// </summary>
    public void confirmName()
    {
        if (srk.text.Length > 30)
        {
            return;
        }
        if (srk.text.Length < 2)
        {
            srk2.text = "名称太短";
            return;
        }
        DataManager.Instance.data.playerName = srk.text;
        DataManager.Instance.savePlayerData();
        DialogMainMenu.Instance.transitionToChoose();
    }
}
