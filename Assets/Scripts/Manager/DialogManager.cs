using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.SceneManagement;
using Assets.Scripts.Utils;

public class DialogManager : MonoBehaviour
{
    [HideInInspector]public Animator npcAnim;
    public GameObject npc;//说话的人
    public int count;//对话次数
    public GameObject breakScreenEffectPrefab;//破碎特效prefab
    [HideInInspector]public GameObject breakScreenEffect;//破碎特效

    public GameObject dialogUICanvas;//对话框Canvas
    public GameObject dialogUI;//对话框
    public TextMeshProUGUI dialogText;//对话文字
    public TextMeshProUGUI dialogText2;//点击继续
    public TextMeshProUGUI skipTip;//快进提示

    public TextMeshProUGUI tishiText1;//关卡提示1
    public TextMeshProUGUI tishiText2;//关卡提示2
    public GameObject gaoshi;//关卡告示牌
    public GameObject zbhks;//准备好开始
    //属性
    public static DialogManager Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
        if (npc == null) return;
        npcAnim = npc.GetComponent<Animator>();
    }

    private void Start()//test
    {
        if(BridgeManager.Instance != null)
        {
            dialogUI.GetComponent<Dialog>().chapter = BridgeManager.Instance.chapter;
            dialogUI.GetComponent<Dialog>().level = BridgeManager.Instance.level;
        }
        if(dialogUI.GetComponent<Dialog>().level == 0 || dialogUI.GetComponent<Dialog>().chapter == 0)//
        {
            dialogUI.GetComponent<Dialog>().level = 2;
            dialogUI.GetComponent<Dialog>().chapter = 1;
        }
        skipTip.text = Application.isMobilePlatform ? "长按 快进" : "“X”快进";
        //对话的初始化
        if (SceneManager.GetActiveScene().name == "Game_Infinite")
        {
            gaoshi.SetActive(false);
            npcAnim.enabled = false;
            npc.SetActive(false);
            this.showTargetDialogAndStartGame(
                "ANCHOR-" + DataManager.Instance.data.playerName + "\n\nBilibili Live",
                "",
                Musics.UltimateBattle, 100, 0
            );
        }
    }
    public void showDialog(string txt, float animateTime = -1)
    {
        dialogUICanvas.SetActive(true);
        dialogText.text = txt;
        if (animateTime < 0) return;
        npcAnim.SetBool("saying", true);
        System.Action sound = animateTime >= 1.5f ? longSaySound : shortSaySound;
        sound.Invoke();
        DOVirtual.DelayedCall(animateTime, () => npcAnim.SetBool("saying", false));
    }

    public void shortSaySound()
    {
        npcAnim.speed = Random.Range(0.4f, 0.5f);
        new []
        {
            Voices.戴夫短1, Voices.戴夫短2, Voices.戴夫短3,
        }
        .random().play();
    }
    public void longSaySound()
    {
        npcAnim.speed = Random.Range(0.7f, 0.9f);
        new[]
        {
            Voices.戴夫长1, Voices.戴夫长2, Voices.戴夫长3,
            Voices.戴夫长4, Voices.戴夫长5, Voices.戴夫长6,
        }
        .random().play();
    }
    public void screamSound()
    {
        new[]
        {
            Voices.戴夫叫1, Voices.戴夫叫2,
        }
        .random().play();
    }
    public void crazySound()
    {
        SoundsManager.playVoice(11);
    }
    public void stopDialoging(string tips1, string tips2, Musics bgm) // 停止对话
    {
        Musics.等待音乐.play(true);
        gaoshi.SetActive(true);
        tishiText1.text = tips1;
        tishiText2.text = tips2;
        npcAnim.enabled = false;
        dialogUICanvas.SetActive(false);
        npc.transform.DOPath(new Vector3[] { new Vector3(-12f, -17.92f, 0) }, 0.1f, PathType.CatmullRom).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            npc.SetActive(false);
            gaoshi.GetComponent<RectTransform>().DOAnchorPos(new Vector2(0, -14f), TestManager.Instance.快进开始游戏前木牌动画 ? 0.01f : 1f).OnComplete(() => {
                npcAnim.SetBool("saying", false);
                DOVirtual.DelayedCall(TestManager.Instance.快进开始游戏前木牌动画 ? 0.01f : 1f, () =>
                {
                    var dialog = dialogUI.GetComponent<Dialog>();
                    this.showTargetDialogAndStartGame(
                        tips1, tips2,
                        bgm, dialog.chapter, dialog.level, false
                    );
                });
            });
        });
    }
    public void breakScreen()
    {
        npcAnim.SetTrigger("shoot");
        DOVirtual.DelayedCall(1.3f, () => {
            CameraManager.Instance.shake(-0.2f);
            SoundsManager.playSounds(36);
            SoundsManager.playSounds(37);
            breakScreenEffect = Instantiate(breakScreenEffectPrefab);
            breakScreenEffect.SetActive(true);
        });
    }
}
