using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using DG.Tweening;
using UnityEngine.SceneManagement;
using Assets.Scripts.Utils;
using System;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public DialogGamingMenu gaming { get => DialogGamingMenu.Instance; }
    public float startSunPoint;
    public GameObject tower;
    public GameObject home;
    public int enemyTowerCount;
    public int friendTowerCount;
    public GameObject tower1, tower2, tower3, tower4, home1, home2;

    public List<HomeNpc> homeNpcPrefabList;

    public GameObject cellListTop;
    public GameObject cellListBottom;
    public GameObject cantPlace;

    //卡槽内部obj
    Vector3 oldAPos;

    public GameObject coinEffect;//爆金币特效粒子

    public Item[] gifts;//通关礼物列表(首次)
    public Item[] giftsCZ;//通关钱袋列表(常驻)

    public int chapter;//当前章节
    public int level;//当前关数
    public GameObject BG;//当前背景
    public GameObject BossDave;//boss1

    //难度AI卡牌
    public List<Card> aiCardTotalBagSRCS;//尸如潮水AI总卡包,升级后就从这里拿新僵尸
    public List<Card> aiCardBagSRCS;//尸如潮水AI卡包

    private float autoSaveTimerSRCS;
    public bool inGame = false; // 当前是否在游戏中，特指“准备 好 开始”之后
    public bool specCellSet = false;// 是否根据关卡情况用新的cell设置,比如矿工无法全屏放置.
    internal bool zombiesComingSoundFlag = false;

    public int enemyEntityCount;
    public int friendEntityCount;

    public int entityLimit;
    public int entityCount;

    protected internal static float[] speeds = { 0.5f, 1.0f, 1.5f, 2.0f };
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        if(gaming.loseUI != null) gaming.loseUI.SetActive(false);
        oldAPos = gaming.cardAreaUI.GetComponent<RectTransform>().localPosition;
    }

    private void Update()
    {
        if (Utils.scene == "Game_Infinite" && inGame)
        {
            autoSaveTimerSRCS += Time.deltaTime;
            if (autoSaveTimerSRCS >= 1)
            {
                saveSRCS();
                autoSaveTimerSRCS = 0;
            }
            扭曲程度Update();
        }
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape)) && inGame) //暂停/继续
        {
            if (gaming.pauseUI.activeInHierarchy)
            {
                gameContinue();
            }
            else gamePause();
        }
        if (Input.GetKeyDown(KeyCode.I) && inGame) //显示/关闭血条
        {
            DataManager.Instance.data.showHpBar = !DataManager.Instance.data.showHpBar;
            DataManager.Instance.savePlayerData();
        }
        if (Utils.scene == "Game_Infinite")
        {
            updateEntityCount();
        }
        setCardAreaUIWithScreen();
    }
    public void setTower(int chapter, int level)
    {
        EntityType entityType = DataManager.Instance.data.towerEntity;
        HomeNpcType homeNpcType = DataManager.Instance.data.homeNpc;
        if (Utils.scene == "Game_Infinite")
        {
            if (DataManager.Instance.data.havePlayedSCRS)
            {
                loadSRCSTowers();
            }
            else
            {
                tower1 = this.newTower(1, new(-4.61f, 0.84f, 0), EntityGroup.friend, entityType,max => max * 3);
                tower2 = this.newTower(2, new(-4.61f, -2.8f, 0), EntityGroup.friend, entityType,max => max * 3);

                enemyTowerCount = 2;
                friendTowerCount = 2;

                home1 = this.newHome(new(-7.9f, -2.27f, 0), EntityGroup.friend, homeNpcType,max => max * 3);
                home2 = this.newHome(new(8.04f, -2.27f, 0), EntityGroup.enemy, HomeNpcType.none, max => max * 999999);
            }
        }
    }
    private void setSun()
    {
        if (Utils.scene == "Game_Infinite" && DataManager.Instance.data.havePlayedSCRS)
        {
            SunManager.Instance.sunPoint = DataManager.Instance.data.sunPointSRCS;
        }
        else SunManager.Instance.sunPoint = startSunPoint;
        SunManager.Instance.enemySunPoint = 0;
    }
    private void setCell(GameObject cellList, bool set)
    {
        for (int i = 0; i < cellList.transform.childCount; i++)
        {
            Cell cell = cellList.transform.GetChild(i).gameObject.GetComponent<Cell>();
            if (set) cell.cellState = CellState.enable;
            else cell.cellState = CellState.disable;
        }
    }
    public void gameOver(EntityGroup winner,bool reveivePacket = false)
    {
        inGame = false;
        CardManager.Instance.cardEnable.Clear();
        CardManager.Instance.cardWaiting.Clear();
        AI_Manager.Instance.aiCardEnable.Clear();
        AI_Manager.Instance.aiCardWaiting.Clear();
        enemyTowerCount = 0;
        friendTowerCount = 0;
        SunManager.Instance.enabled = false;
        AI_Manager.Instance.enabled = false;
        if (Utils.scene == "Game_Infinite") //尸如潮水模式结束
        {
            GameObject[] allEntity = GameObject.FindGameObjectsWithTag("Entity");
            GameObject[] allTower = GameObject.FindGameObjectsWithTag("Tower");
            GameObject[] allHome = GameObject.FindGameObjectsWithTag("Home");
            GameObject[] allObjects = allEntity.Concat(allTower).ToArray().Concat(allHome).ToArray();
            foreach (GameObject entity in allObjects)
            {
                Destroy(entity);
            }
            gaming.cardAreaUI.SetActive(false);
            lose();
        }
        level = 0;
        chapter = 0;
    }
    public void gameStart(int chapter,int level)
    {
        Time.timeScale = 1;
        CardManager.Instance.checkCard();
        if (Utils.scene == "Game_Infinite")// 尸如潮水模式开始 (新手教程结束)
        {
            if (DataManager.Instance.data.havePlayedSCRS)
            {
                loadSRCSEntities();
                loadSRCSBuffs();
            }
            gaming.cardAreaUI.SetActive(true);
            gaming.扭曲程度UI.SetActive(true);
            DialogKingShop.Instance.doorLevel.SetActive(true);
            DialogKingShop.Instance.doorLevel.GetComponent<Image>().sprite = ImageManager.Instance.levelIcon[DataManager.Instance.data.towerLevel - 1];
            gaming.speedKeyboard.SetActive(!Application.isMobilePlatform);
            gaming.speedButton.GetComponent<Image>().sprite = ImageManager.Instance.alarms[Array.IndexOf(speeds, DataManager.Instance.data.gameSpeed)];
            setCell(cellListTop, true);
            setCell(cellListBottom, true);
            gaming.cardAreaUI.SetActive(true);

            cantPlace.GetComponent<SpriteRenderer>().sprite = ImageManager.Instance.cantPlace[3];

            setSun();

            if(DataManager.Instance.data.homeNpc != HomeNpcType.none) home1.GetComponent<Home>().transitionToActivate();

            SunManager.Instance.enabled = true;
            SunManager.Instance.addTime = 3;
            AI_Manager.Instance.enabled = true;
            this.chapter = chapter;
            this.level = level;

            AI_Manager.Instance.setAI();
            if (chapter == 100)
            {
                switch (level)
                {
                    case 0:
                        AI_Manager.Instance.refreshCardList();
                        AI_Manager.Instance.difficult = -1;
                        break;
                }
            }
            DataManager.Instance.data.havePlayedSCRS = true;
            saveSRCS();
            AI_Manager.Instance.setAI();
            LiveEventManager.aboutInvoke?.Invoke();
            LiveEventManager.aboutInvoke = null;
            DialogGamingMenu.Instance.maxScoreSRCS = DataManager.Instance.data.maxScoreSRCS;
        }
        inGame = true;
    }
    /// <summary>
    /// 游戏暂停
    /// </summary>
    public void gamePause()
    {
        bool inKingShopUI = DialogKingShop.Instance == null ? false : DialogKingShop.Instance.inKingShopUI;
        if (inKingShopUI || DialogTextbook.Instance.inTextbook) return;
        gaming.pauseUI.SetActive(true);
        SoundsManager.pauseMusic();
        Sounds.pause.play();
        Time.timeScale = 0f;
    }
    /// <summary>
    /// 游戏继续
    /// </summary>
    public void gameContinue()
    {
        if (DialogSettings.Instance.inSetting) return;
        gaming.pauseUI.SetActive(false);
        SoundsManager.resumeMusic();
        float speed = DataManager.Instance.data.gameSpeed;
        Time.timeScale = speed;
        if(gaming.speedButton != null)
        {
            int temp = Array.IndexOf(speeds, speed);
            gaming.speedButton.GetComponent<Image>().sprite = ImageManager.Instance.alarms[temp];
        }
    }
    /// <summary>
    /// 寻找守门NPC的prefab
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public HomeNpc getHomeNpcPrefab(HomeNpcType type)
    {
        foreach(HomeNpc npc in homeNpcPrefabList)
        {
            if (npc.homeNpcType == type) return npc;
        }
        return null;
    }

    public void win() // 发放奖励,游戏结束
    {
        //todo chapter 2
    }
    public void lose()
    {
        var dat = DataManager.Instance.data;
        SoundsManager.stopMusic();
        Musics.失败音乐.play(false);
        gaming.loseUI.SetActive(true);
        if (dat.scoreSRCS > dat.maxScoreSRCS) dat.maxScoreSRCS = dat.scoreSRCS;
        DialogGamingMenu.Instance.loseUITXT.text = "游戏结束\n当前分数: " + dat.scoreSRCS + "\n最高分数" + dat.maxScoreSRCS + "\n游戏将于10秒后自动重开!";
        DOVirtual.DelayedCall(10f, () =>
        {
            restartGame();
        });
    }
    
    // 加载场景
    private void changeSceneAni(string sceneName, float delay = 5f, Action sth = null,bool whiteBG = false)
    {
        UIManager.Instance.PFReRegisterUI();
        if (whiteBG && Time.timeScale != 0)
        {
            gaming.jiesuanWhite.SetActive(true);
            gaming.jiesuanWhite.GetComponent<UI_FadeInFadeOut>().UI_FadeIn_Event();
        }
        DOVirtual.DelayedCall(delay, () =>
        {
            if (sth != null) sth.Invoke();
            SceneManager.LoadScene(sceneName);
        });
    }
    public void changeScene(string sceneName) //常规
    {
        inGame = false;
        changeSceneAni(sceneName, 5f,null,true);

    }
    public void changeScene(string sceneName,float delay) //常规
    {
        inGame = false;

        changeSceneAni(sceneName, delay, null,true);
    }
    public void changeScene2(string sceneName) //lose
    {
        inGame = false;
        gaming.loseUI.SetActive(false);
        changeSceneAni(sceneName, 0.5f);
    }
    public void changeScene3(string sceneName) 
    {
        inGame = false;
        if (sceneName == "GameMenu") ConnectViaCode.Instance?.LinkEnd();
        if (Utils.scene == "Game_Infinite")
        {
            saveSRCS();
        }
        changeSceneAni(sceneName, 1f, () => Time.timeScale = 1f);
    }
    /// <summary>
    /// 加载无尽模式防御塔和家
    /// </summary>
    public void loadSRCSTowers() 
    {
        zombiesComingSoundFlag = true;
        var dat = DataManager.Instance.data;
        foreach (var tower in dat.allTowersSRCS)
        {
            tower.load();
        }
        foreach (var entity in dat.allEntitiesSRCS)
        {
            if (entity.tag == "Home")
            {
                entity.load();
            }
        }
        enemyTowerCount = 2;
        friendTowerCount = dat.allTowersSRCS.Count;
    }
    /// <summary>
    /// 加载无尽模式实体 (不包括家)
    /// </summary>
    public void loadSRCSEntities()
    {
        var dat = DataManager.Instance.data;
        foreach (var entity in dat.allEntitiesSRCS)
        {
            if (entity.tag != "Home")
            {
                entity.load();
            }
        }
    }
    /// <summary>
    /// 加载实体的BUFF
    /// </summary>
    public void loadSRCSBuffs()
    {
        var dat = DataManager.Instance.data;
        foreach (var buff in dat.allBuffsSRCS)
        {
            buff.load();
        }
    }
    /// <summary>
    /// 保存无尽模式进度
    /// </summary>
    public void saveSRCS()
    {
        var dat = DataManager.Instance.data;
        if (!dat.havePlayedSCRS) return;

        List<SavedEntity> savedEntities = new List<SavedEntity>();
        List<SavedTower> savedTowers = new List<SavedTower>();
        List<SavedBuff> savedBuffs = new List<SavedBuff>();
        GameObject[] homes = GameObject.FindGameObjectsWithTag("Home"); // 家当作普通实体保存
        IEnumerable<GameObject> entities = homes.Concat(GameObject.FindGameObjectsWithTag("Entity"));
        foreach (GameObject gameObject in entities)
        {
            if (gameObject == null) return;
            Entity entity = gameObject.GetComponent<Entity>();
            if (entity == null) continue;
            if (entity.hasParent) continue;
            var saved = entity.save();

            if (saved == null || savedEntities.Contains(saved)) continue;

            savedEntities.Add(saved);
            if(entity.buffList.Count != 0)
            {
                foreach (Buff buff in entity.buffList)
                {
                    var savedBuff = buff.save();

                    if (savedBuff == null || savedBuffs.Contains(savedBuff)) continue;
                    savedBuffs.Add(savedBuff);
                }
            }
        }
        GameObject[] towers = GameObject.FindGameObjectsWithTag("Tower");
        foreach (GameObject gameObject in towers)
        {
            Tower tower = gameObject.GetComponent<Tower>();
            var saved = tower.save();

            if (saved == null || savedTowers.Contains(saved)) continue;
            savedTowers.Add(saved);
        }
        // 游戏开始之前自动保存就在运行了，啥都没有的时候不保存
        if (savedEntities.Count == 0 && savedTowers.Count == 0) return;
        dat.sunPointSRCS = SunManager.Instance.sunPoint;
        dat.allEntitiesSRCS = savedEntities;
        dat.allTowersSRCS = savedTowers;
        dat.allBuffsSRCS = savedBuffs;
        DataManager.Instance.savePlayerData();
    }
    /// <summary>
    /// 更新实体数量SRCS
    /// </summary>
    private void updateEntityCount()
    {
        entityCount = Utils.findAllEntities().Count;
        enemyEntityCount = Utils.findAllEntitiesByGroup(EntityGroup.enemy).Count;
        friendEntityCount = Utils.findAllEntitiesByGroup(EntityGroup.friend).Count;
    }
    /// <summary>
    /// 重新开始尸如潮水模式
    /// </summary>
    public void resetSRCS()
    {
        var dat = DataManager.Instance.data;
        if (dat.scoreSRCS > dat.maxScoreSRCS) dat.maxScoreSRCS = dat.scoreSRCS;
        dat.havePlayedSCRS = false;
        dat.allBuffsSRCS.Clear();
        dat.allEntitiesSRCS.Clear();
        dat.allTowersSRCS.Clear();
        dat.scoreSRCS = 0;
        dat.towerLevel = 1;
        DataManager.Instance.savePlayerData();
    }
    /// <summary>
    /// 游戏重开
    /// </summary>
    public void restartGame()
    {
        Time.timeScale = 1f;
        UIManager.Instance.PFReRegisterUI();
        if (Utils.scene == "Game_Infinite")
        {
            resetSRCS();
        }
        SceneManager.LoadScene(Utils.scene);
    }
    public void summonDaveBoss()//1-8
    {
        Instantiate(BossDave);
    }
    public void 扭曲程度Update()
    {
        if (gaming.扭曲程度TXT == null) return;
        DataManager.Instance.data.scoreSRCS += Time.deltaTime * 10 * (1 + DataManager.Instance.data.towerLevel * 0.1f) + DataManager.Instance.data.scoreSRCS * 0.00001f * Time.timeScale;
        gaming.扭曲程度TXT.text = "园区空间-扭曲程度：" + Mathf.Floor(DataManager.Instance.data.scoreSRCS) + "  最高: " + DataManager.Instance.data.maxScoreSRCS + "     当前难度系数: " + AI_Manager.Instance.difficult;
    }
    public void setCardAreaUIWithScreen()
    {
        float 屏幕比例 = (float)((float)Screen.width / (float)Screen.height);
        if(屏幕比例 < 16f / 9f)
        {
            Vector3 r1 = oldAPos;
            r1.y += ((16f / 9f - 屏幕比例) / 0.27f) * 90f;
            gaming.cardAreaUI.GetComponent<RectTransform>().localPosition = r1;
        }
        else
        {
            gaming.cardAreaUI.GetComponent<RectTransform>().localPosition = oldAPos;
        }
    }
}
