using System;
using UnityEngine;
public class DialogOpenLive : MonoBehaviour, UIHelper
{
    public static DialogOpenLive Instance { get; private set; }
    public string GetName()
    {
        return "Live";
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        UIManager.registerUI(this, true);
    }
    [Action("open live")]
    public void openLive()
    {
        BilibiliLoginManager.Instance.Show();
    }
    [Action("close")]
    public void closeDialog()
    {
        BilibiliLoginManager.Instance.Hide();
    }
}
