using System;
using System.Collections.Generic;
using System.IO;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using System.Text;
using UnityEngine;
using Assets.Scripts.Utils;
using OpenBLive.Runtime.Data;
using TMPro;
public class LiveEventManager : MonoBehaviour
{
    public static LiveEventManager Instance { get; private set; }
    public FlyingDanmaku danmakuPrefab;
    public static Action aboutInvoke;
    private static Color milkBlue = new Color(166f/255f, 249f/255f, 1);
    private static Color milkYellow = new Color(Color.yellow.r, 1, Color.yellow.b);
    private static Color milkRed = new Color(1, 194f/255f, 194f / 255f);
    private static bool openFlyingDanmaku;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        ConnectViaCode.Instance.ConnectSuccess += () =>
        {
            var cvClient = ConnectViaCode.Instance.m_WebSocketBLiveClient;
            cvClient.OnDanmaku += onDm;
            cvClient.OnGift += onGift;
            cvClient.OnLike += onLike;
            cvClient.OnGuardBuy += onGuard;
        };
        print("已注册直播事件");
    }
    private void Start()
    {
        loadLiveEvent();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L)) //重载配置文件
        {
            loadLiveEvent();
        }
    }
    private void OnApplicationQuit()
    {
        ConnectViaCode.Instance?.LinkEnd();
    }
    private static readonly Encoding encoding = new UTF8Encoding(false);
    public static string liveEventFilePath = (Application.isEditor ?
    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + Path.DirectorySeparatorChar + ".cpzLiveEditor" : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + Path.DirectorySeparatorChar + ".cpzLive") + Path.DirectorySeparatorChar + "LiveConfig.yml";  // YAML文件路径
    public static Dictionary<string, LiveEvent> liveEvents = new Dictionary<string, LiveEvent>();
    public static Dictionary<string, LiveEvent> ActingliveEvents = new Dictionary<string, LiveEvent>();
    public static void loadLiveEvent()
    {
        liveEvents.Clear();
        ActingliveEvents.Clear();
        var yaml = File.Exists(liveEventFilePath) ? File.ReadAllText(liveEventFilePath) : null;
        if (yaml == null)
        {
            var liveConfigYaml = new Dictionary<string, Dictionary<string, object>>()
            {
                {
                    "Danmaku",new Dictionary<string, object>()
                    {
                        {
                            "示例弹幕模板",new Dictionary<string, object>()
                            {
                                { "Time", 1 },
                                {
                                    "Actions", new List<string>
                                    {

                                    }
                                }
                            }
                        }
                    }
                },
                {
                    "Like",new Dictionary<string, object>()
                    {
                        {
                            "示例点赞",new Dictionary<string, object>()
                            {
                                { "Time", 1 },
                                {
                                    "Actions", new List<string>
                                    {

                                    }
                                }
                            }
                        }
                    }
                },
                {
                    "Gift",new Dictionary<string, object>()
                    {
                        {
                            "示例礼物名称",new Dictionary<string, object>()
                            {
                                { "Time", 1 },
                                {
                                    "Actions", new List<string>
                                    {

                                    }
                                }
                            }
                        }
                    }
                },
                {
                    "Guard",new Dictionary<string, object>()
                    {
                        {
                            "Guard_lv1",new Dictionary<string, object>()
                            {
                                { "Time", 1 },
                                {
                                    "Actions", new List<string>
                                    {

                                    }
                                }
                            }
                        },
                        {
                            "Guard_lv2",new Dictionary<string, object>()
                            {
                                { "Time", 1 },
                                {
                                    "Actions", new List<string>
                                    {

                                    }
                                }
                            }
                        },
                        {
                            "Guard_lv3",new Dictionary<string, object>()
                            {
                                { "Time", 1 },
                                {
                                    "Actions", new List<string>
                                    {

                                    }
                                }
                            }
                        },
                    }
                }
            };
            var serializer = new SerializerBuilder().WithNamingConvention(CamelCaseNamingConvention.Instance).Build();
            string yamlContent = serializer.Serialize(liveConfigYaml);

            File.WriteAllText(liveEventFilePath, addCommentsToYaml(yamlContent));
            print("Null live config,created a new");
            loadLiveEvent();
            return;
        }
        var deserializer = new DeserializerBuilder().WithNamingConvention(CamelCaseNamingConvention.Instance).Build();
        var yamlObject = deserializer.Deserialize<Dictionary<string, Dictionary<string, Dictionary<string, object>>>>(yaml);

        //process all events
        processToLiveEventAndAdd(yamlObject["Danmaku"], LiveEventType.Danmaku);
        processToLiveEventAndAdd(yamlObject["Gift"], LiveEventType.Gift);
        processToLiveEventAndAdd(yamlObject["Like"], LiveEventType.Like);
        processToLiveEventAndAdd(yamlObject["Guard"], LiveEventType.Guard);
    }
    private static string addCommentsToYaml(string yaml)
    {
        var commentedYaml = "# 配置文件：直播事件配置\n" +
            "# 常用变量 %sender% - 触发者b站昵称,作用群体: { All: 全体实体 || AllSelf: 全体己方实体 || AllEnemies: 全体敌方实体 }\n" +
            "# Time: 需求次数\n" +
            "# Actions: 执行的事件\n" +
            "# 给实体添加Buff: [buff]<BUFF的Type>;<时间(s)>;<作用群体>\n" +
            "# 杀死实体: [kill]<作用群体>\n" +
            "# 生成实体到门前(主要用于僵尸): [spawn]<实体ID,与卡牌ID一样>;<数量>\n" +
            "# 产生漂浮弹幕: [dm]<弹幕内容,支持%sender%>;<字号,默认为22>\n" + yaml;
        commentedYaml = commentedYaml.Replace("Danmaku:", "\n# 弹幕事件\nDanmaku:")
                                      .Replace("Like:", "# 点赞事件(需开播)\nLike:")
                                      .Replace("Gift:", "# 礼物事件\nGift:")
                                      .Replace("Guard:", "# (1月 = 1次)大航海事件\nGuard:")
                                      .Replace("Guard_lv1:", "# (不可删或修改)总督\n  Guard_lv1:")
                                      .Replace("Guard_lv2:", "# (不可删或修改)提督\n  Guard_lv2:")
                                      .Replace("Guard_lv3:", "# (不可删或修改)舰长\n  Guard_lv3:");
        return commentedYaml;
    }
    public static void processToLiveEventAndAdd(Dictionary<string, Dictionary<string, object>> Tevent,LiveEventType liveEventType)
    {
        foreach (var key in Tevent.Keys)
        {
            var T = Tevent[key];
            LiveEvent liveEvent = new LiveEvent();
            foreach (var key1 in T.Keys)
            {
                switch (key1)
                {
                    case "Actions":
                        var actions = T[key1] as List<object>;
                        foreach (var st in actions)
                        {
                            var str = st.ToString();
                            if (str.StartsWith("[kill]"))
                            {
                                liveEvent.eventActions += ((string u) =>
                                {
                                    string[] split = str.Substring(6).Split(";");
                                    var entities = new List<Entity>();
                                    switch (split[0])
                                    {
                                        case "AllEnemies":
                                            entities = Utils.findAllEntitiesByGroup(EntityGroup.enemy);
                                            break;
                                        case "AllSelf":
                                            entities = Utils.findAllEntitiesByGroup(EntityGroup.friend);
                                            break;
                                        case "All":
                                            entities = Utils.findAllEntities();
                                            break;
                                    }
                                    letEntitiesDie(entities);
                                });
                            }
                            if (str.StartsWith("[buff]"))
                            {
                                liveEvent.eventActions += ((string u) =>
                                {
                                    string[] split = str.Substring(6).Split(";");
                                    Enum.TryParse(split[0], out BuffType buffType);
                                    var buffTime = float.Parse(split[1]);
                                    var b = BuffManager.Instance;
                                    var entities = new List<Entity>();
                                    switch (split[2])
                                    {
                                        case "AllEnemies":
                                            entities = Utils.findAllEntitiesByGroup(EntityGroup.enemy);
                                            break;
                                        case "AllSelf":
                                            entities = Utils.findAllEntitiesByGroup(EntityGroup.friend);
                                            break;
                                        case "All":
                                            entities = Utils.findAllEntities();
                                            break;
                                    }
                                    addBuffToEntities(entities, buffTime, buffType);
                                });
                            }
                            if (str.StartsWith("[dm]"))
                            {
                                liveEvent.eventActions += ((string u) =>
                                {
                                    string[] split = str.Substring(4).Split(";");
                                    var dmMsg = split[0].Replace("%sender%",u);
                                    var dmSize = float.Parse(split.Length < 2 ? "23" : split[1]);
                                    var dmColor = milkBlue;
                                    Instance.summonFlyingDanmaku(dmMsg, dmSize, dmColor);
                                });
                            }
                            if (str.StartsWith("[spawn]"))
                            {
                                liveEvent.eventActions += ((string u) =>
                                {
                                    string[] split = str.Substring(7).Split(";");
                                    var entityType = (EntityType)Enum.GetValues(typeof(EntityType)).GetValue(int.Parse(split[0]));
                                    var count = int.Parse(split[1]);
                                    for(int i = 0; i < count; i++)
                                    {
                                        summonEntityByLive(entityType, Utils.findCellById(22), u);
                                    }
                                });
                            }
                        }
                        break;
                    case "Time":
                        var time = int.Parse(T[key1].ToString());
                        liveEvent.time = time;
                        break;
                }
                liveEvent.type = liveEventType;
                if (!liveEvents.ContainsKey(key))
                {
                    liveEvents.Add(key, liveEvent);
                    print("Loaded:" + key + "," + liveEvent.type);
                }
            }
        }
    }
    public static void onDm(Dm dm)
    {
        aboutInvoke += () =>
        {
            if (!GameManager.Instance.inGame) return;
            var msg = dm.msg;
            var senderName = dm.userName;
            Instance.summonFlyingDanmaku(msg, 22, Color.white, false);
            //config event
            foreach (var key in liveEvents.Keys)
            {
                if (key.Equals(msg))
                {
                    var le = liveEvents[msg];
                    if (le.type != LiveEventType.Danmaku) continue;
                    LiveEvent ale = null;
                    if (!ActingliveEvents.ContainsKey(msg))
                    {
                        ale = new LiveEvent(le.time, le.eventActions, le.type);
                        ActingliveEvents.Add(msg, ale);
                    }
                    else
                    {
                        ale = ActingliveEvents[msg];
                    }
                    if (ale == null) continue;
                    ale.time--;
                    if (ale.time <= 0)
                    {
                        ale.eventActions?.Invoke(senderName);
                        ActingliveEvents.Remove(msg);
                    }
                    return;
                }
            }

            //summon or shovel event time:1
            if ((Char.IsDigit(msg[0]) || msg.StartsWith("-1")) && Char.IsDigit(msg[msg.Length - 1]))
            {
                var spi = msg.Split(' ');
                if (int.Parse(spi[0]) > 21) return;
                var currentCell = Utils.findCellById((int.Parse(spi[1]) - 1) * 7 + int.Parse(spi[2]));
                if (int.Parse(spi[0]) == -1)
                {
                    if (currentCell.currentEntity != null)
                    {
                        if (currentCell.currentEntity.isZombie()) return;
                        Sounds.种植物.play();
                        Sounds.使用铲子.play();
                        if (currentCell.currentEntity.anim != null)
                        {
                            currentCell.currentEntity.anim.SetBool("Die", true);
                        }
                        else
                        {
                            currentCell.currentEntity.entityDie();
                        }
                        Instance.summonFlyingDanmaku(senderName + "铲除了" + currentCell.currentEntity.entityType, 22, milkYellow);
                    }
                    return;
                }
                var entityType = (EntityType)Enum.GetValues(typeof(EntityType)).GetValue(int.Parse(spi[0]));
                var card = Utils.findCardByEntityType(entityType);
                if (card.needSunPoint > SunManager.Instance.sunPoint)
                {
                    Instance.summonFlyingDanmaku(senderName + "尝试放置" + entityType + ",可惜阳光不够.", 22, milkYellow);
                    print("阳光不够!");
                    return;
                }

                summonEntityByLive(entityType, currentCell, senderName);
                SunManager.Instance.changeSun(card.needSunPoint * -1);
                return;
            }
        };
        if (GameManager.Instance.inGame)
        {
            aboutInvoke?.Invoke();
            aboutInvoke = null;
        }
    }
    public static void onGift(SendGift gift)
    {
        aboutInvoke += () =>
        {
            var giftName = gift.giftName;
            var senderName = gift.userName;
            Instance.summonFlyingDanmaku(senderName + "赠送了" + giftName + "*" + gift.giftNum, 32, milkRed, false);
            foreach (var key in liveEvents.Keys)
            {
                if (key.Equals(giftName))
                {
                    var le = liveEvents[giftName];
                    if (le.type != LiveEventType.Gift) continue;
                    LiveEvent ale = null;
                    if (!ActingliveEvents.ContainsKey(giftName))
                    {
                        ale = new LiveEvent(le.time, le.eventActions, le.type);
                        ActingliveEvents.Add(giftName, ale);
                    }
                    else
                    {
                        ale = ActingliveEvents[giftName];
                    }
                    if (ale == null) return;
                    for (int i = 0; i < (int)gift.giftNum; i++)
                    {
                        ale.time--;
                        if (ale.time <= 0)
                        {
                            ale.eventActions?.Invoke(senderName);
                            if (i >= (int)gift.giftNum - 1) ActingliveEvents.Remove(giftName);
                            else
                            {
                                ale.time = le.time;
                            }
                        }
                    }
                }
            }
        };
        if (GameManager.Instance.inGame)
        {
            aboutInvoke?.Invoke();
            aboutInvoke = null;
        }
    }
    public static void onLike(Like like)
    {
        aboutInvoke += () =>
        {
            var likerName = like.uname;
            Instance.summonFlyingDanmaku(likerName + "点赞了", 21, Color.white, false);
            foreach (var key in liveEvents.Keys)
            {
                var le = liveEvents[key];
                if (le.type != LiveEventType.Like) continue;
                LiveEvent ale = null;
                if (!ActingliveEvents.ContainsKey(key))
                {
                    ale = new LiveEvent(le.time, le.eventActions, le.type);
                    ActingliveEvents.Add(key, ale);
                }
                else
                {
                    ale = ActingliveEvents[key];
                }
                if (ale == null) return;
                ale.time--;
                if (ale.time <= 0)
                {
                    ale.eventActions?.Invoke(likerName);
                    ActingliveEvents.Remove(key);
                }
            }
        };
        if (GameManager.Instance.inGame)
        {
            aboutInvoke?.Invoke();
            aboutInvoke = null;
        }
    }
    public static void onGuard(Guard guard)
    {
        aboutInvoke += () =>
        {
            var userName = guard.userInfo.userName;
            string guardType = "舰长";
            string guardKey = "Guard_lv" + guard.guardLevel;
            switch (guard.guardLevel)
            {
                case 1:
                    guardType = "总督";
                    break;
                case 2:
                    guardType = "提督";
                    break;
                case 3:
                    guardType = "舰长";
                    break;
            }
            Instance.summonFlyingDanmaku(userName + "开通了" + guardType + guard.guardNum + "个月!", 30, Color.white, true);
            foreach (var key in liveEvents.Keys)
            {
                var le = liveEvents[key];
                if (le.type != LiveEventType.Guard) continue;
                if (key.Equals(guardKey))
                {
                    LiveEvent ale = null;
                    if (!ActingliveEvents.ContainsKey(key))
                    {
                        ale = new LiveEvent(le.time, le.eventActions, le.type);
                        ActingliveEvents.Add(key, ale);
                    }
                    else
                    {
                        ale = ActingliveEvents[key];
                    }
                    if (ale == null) return;
                    for (int i = 0; i < (int)guard.guardNum; i++)
                    {
                        ale.time--;
                        if (ale.time <= 0)
                        {
                            ale.eventActions?.Invoke(userName);
                            if (i >= (int)guard.guardNum - 1) ActingliveEvents.Remove(key);
                            else
                            {
                                ale.time = le.time;
                            }
                        }
                    }
                }
            }
        };
        if (GameManager.Instance.inGame)
        {
            aboutInvoke?.Invoke();
            aboutInvoke = null;
        }
    }
    public void summonFlyingDanmaku(string txt,float size,Color color,bool colorful = false)
    {
        if (!DataManager.Instance.data.openFlyingDanmaku) return;
        var dp = Instantiate(danmakuPrefab).GetComponent<TextMeshProUGUI>();
        if (colorful) dp.color = new Color(UnityEngine.Random.Range(0f, 1f), 1, UnityEngine.Random.Range(0f, 1f));
        else dp.color = color;
        dp.text = txt;
        dp.fontSize = size;
    }

    #region 放置实体
    /// <summary>
    /// 放置实体
    /// </summary>
    /// <param name="entityType"></param>
    /// <param name="cell"></param>
    /// <param name="entityName"></param>
    public static void summonEntityByLive(EntityType entityType, Cell cell, string entityName)
    {
        if(cell == null) return;
        if (cell.currentEntity != null && HandManager.Instance.getEntityPrefeb(entityType).moveSpeed == 0)
        {
            Instance.summonFlyingDanmaku(entityName + "尝试放置" + entityType + ",可惜格子被占用.", 22, milkYellow);
            Debug.Log("格子已存在实体! Cell Id:" + cell.ID);
            return;
        }
        Instance.summonFlyingDanmaku(entityName + "放置了" + entityType, 22, milkYellow);
        cell.addEntityByLive(entityType, EntityGroup.friend,entityName);
    }
    #endregion

    #region 添加BUFF到实体
    /// <summary>
    /// 添加BUFF到实体
    /// </summary>
    /// <param name="entities"></param>
    /// <param name="buffTime"></param>
    /// <param name="buffType"></param>
    public static void addBuffToEntities(Entity e, float buffTime, BuffType buffType)
    {
        BuffManager.Instance.addBuff(e, buffTime, buffType);
    }
    /// <summary>
    /// 添加BUFF到实体
    /// </summary>
    /// <param name="entities"></param>
    /// <param name="buffTime"></param>
    /// <param name="buffType"></param>
    public static void addBuffToEntities(List<Entity> entities, float buffTime, BuffType buffType)
    {
        if (entities == null)
        {
            print("null entity list");
            return;
        }
        foreach (Entity e in entities)
        {
            if (e == null) continue;
            BuffManager.Instance.addBuff(e, buffTime, buffType);
        }
    }
    #endregion

    #region 使实体死亡
    /// <summary>
    /// 使实体死亡
    /// </summary>
    /// <param name="entities"></param>
    public static void letEntitiesDie(Entity e)
    {
        var anim = e.GetComponent<Animator>();
        if (e.hasParent) return;
        e.maxHitpoint = 0;
        e.hitpoint = 0;
        if (e.moveSpeed != 0) e.moveSpeed = 0.00001f;
        if (e.agent != null) e.agent.speed = e.moveSpeed;
        if (anim != null) anim.SetBool("Die", true);
        else e.entityDie();
    }
    /// <summary>
    /// 使实体死亡
    /// </summary>
    /// <param name="entities"></param>
    public static void letEntitiesDie(List<Entity> entities)
    {
        foreach (Entity e in entities)
        {
            var anim = e.GetComponent<Animator>();
            if (e.hasParent) continue;
            e.maxHitpoint = 0;
            e.hitpoint = 0;
            if (e.moveSpeed != 0) e.moveSpeed = 0.00001f;
            if(e.agent != null) e.agent.speed = e.moveSpeed;
            if (anim != null) anim.SetBool("Die", true);
            else e.entityDie();
        }
    }
    #endregion

}
