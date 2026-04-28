using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.Burst.Intrinsics;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;
using WebSocketSharp;
using WebSocketSharp.Server;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace Assets.Scripts.Utils
{
    static class Utils
    {
        public static string scene
        {
            get
            {
                return SceneManager.GetActiveScene().name;
            }
        }

        public static void run(Action action)
        {
            BridgeManager.Instance.BeginInvoke(action);
        }

        /// <summary>
        /// 获取两个2D碰撞箱之间的最近距离
        /// </summary>
        /// <returns></returns>
        public static float dist(this Collider2D one, Collider2D another)
        {
            return Vector3.Distance(one.ClosestPoint(another.bounds.center), another.ClosestPoint(one.bounds.center));
        }
        /// <summary>
        /// 比较介于某两个值间
        /// </summary>
        /// <param name="compNum"></param>
        /// <param name="minNum"></param>
        /// <param name="maxNum"></param>
        /// <returns></returns>
        public static bool between(this int compNum,int minNum,int maxNum)
        {
            return compNum > minNum && compNum < maxNum;
        }
        public static bool between(this float compNum, float minNum, float maxNum)
        {
            return compNum > minNum && compNum < maxNum;
        }
        public static bool between(this double compNum, double minNum, double maxNum)
        {
            return compNum > minNum && compNum < maxNum;
        }
        /// <summary>
        /// 判断阵营是否为friend方
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>

        public static bool isFriend(this EntityGroup group)
        {
            return group == EntityGroup.friend;
        }
        /// <summary>
        /// 移动UI到transform的坐标
        /// </summary>
        /// <param name="ui"></param>
        /// <param name="pos"></param>
        public static void uiMove(GameObject ui, Vector3 pos)
        {
            if (ui == null) return;
            Vector2 mScreenPos = Camera.main.WorldToScreenPoint(pos);
            Vector2 mRectPos;
            if (ui.transform.parent.GetComponent<Canvas>() == null)
            {
                Debug.Log("null uiParent");
                return;
            }
            RectTransformUtility.ScreenPointToLocalPointInRectangle(ui.transform.parent.GetComponent<Canvas>().GetComponent<RectTransform>(), mScreenPos, null, out mRectPos);
            ui.GetComponent<RectTransform>().anchoredPosition = mRectPos;
        }

        public static GameObject newTower(this GameManager gm, int towerID, Vector3 pos, EntityGroup entityGroup, EntityType attachEntityType,Func<float, float> overrideHP = null)
        {
            var tower = GameObject.Instantiate(gm.tower, pos, Quaternion.identity).GetComponent<Tower>();
            tower.entityGroup = entityGroup;
            tower.towerID = towerID;
            if (overrideHP != null)
            {
                var maxHp = overrideHP.Invoke(tower.towerMaxHp);
                tower.towerMaxHp = maxHp;
            }

            if (scene == "Game_Infinite")
            {
                tower.updateTranslate();
            }
            tower.towerHp = tower.towerMaxHp;
            tower.trueHpBarInner.sprite = ImageManager.Instance.hpBarImages[entityGroup.isFriend() ? 4 : 5];

            Vector3 currentPos = tower.transform.position;
            currentPos.x += tower.offsetX; currentPos.y += tower.offsetY;

            tower.putEntity(currentPos, attachEntityType);
            return tower.gameObject;
        }

        public static GameObject newHome(this GameManager gm, Vector3 pos, EntityGroup entityGroup, HomeNpcType homeNpcType, Func<float, float> overrideHP = null)
        {
            var home = GameObject.Instantiate(gm.home, pos, Quaternion.identity);
            home.GetComponent<Entity>().entityGroup = entityGroup;
            home.GetComponent<Entity>().transitionToDisable();
            home.GetComponent<Entity>().hpBar.sprite = ImageManager.Instance.hpBarImages[entityGroup.isFriend() ? 8 : 9];
            home.GetComponent<Entity>().hpBarInner.sprite = ImageManager.Instance.hpBarImages[entityGroup.isFriend() ? 6 : 7];
            home.GetComponent<Entity>().hpBar.GetComponent<RectTransform>().localScale *= 1.5f;
            if (overrideHP != null)
            {
                var maxHp = overrideHP.Invoke(home.GetComponent<Entity>().maxHitpoint);
                home.GetComponent<Entity>().maxHitpoint = maxHp;
            }

            if(scene == "Game_Infinite")
            {
                home.GetComponent<Home>().updateHomeTranslate();
                home.GetComponent<Entity>().hitpoint = home.GetComponent<Entity>().maxHitpoint;
            }

            if(homeNpcType != HomeNpcType.none)
            {
                HomeNpc homeNpc = GameObject.Instantiate(GameManager.Instance.getHomeNpcPrefab(homeNpcType));
                homeNpc.GetComponent<HomeNpc>().home = home.GetComponent<Home>();

                homeNpc.transform.position = new Vector3(entityGroup == EntityGroup.friend ? -8.46f : 8.538f, -3.83f, 0);
                homeNpc.transform.localScale = new Vector3(entityGroup == EntityGroup.friend ? -0.45f : 0.45f, 0.45f, 0.45f);
                homeNpc.target.GetComponent<SpriteRenderer>().sprite = homeNpc.target.GetComponent<Home_Target>().aimSprite[entityGroup == EntityGroup.enemy ? 1 : 0];

                home.GetComponent<Home>().npc = homeNpc.GetComponent<HomeNpc>();
                home.GetComponent<Home>().npc.gameObject.SetActive(false);
            }
            return home;
        }

        public static void showTargetDialogAndStartGame(this DialogManager dm, string tips1, string tips2, Musics bgm, int chapter, int level, bool waitMusic = true)
        {
            if (waitMusic) Musics.等待音乐.play(true);
            dm.gaoshi.SetActive(true);
            dm.tishiText1.text = tips1;
            dm.tishiText2.text = tips2;
            dm.gaoshi.GetComponent<RectTransform>().DOAnchorPos(new Vector2(0, -14f), TestManager.Instance.快进开始游戏前木牌动画 ? 0.01f : 1f).OnComplete(() => {
                //测试的时候可以改成0.1s 
                DOVirtual.DelayedCall(TestManager.Instance.快进开始游戏前木牌动画 ? 0.01f : 2f, () =>
                {
                    dm.gaoshi.GetComponent<RectTransform>().DOAnchorPos(new Vector2(0, 960f), TestManager.Instance.快进开始游戏前木牌动画 ? 0.01f : 1f).OnComplete(() => {
                        GameManager.Instance.setTower(chapter,level);
                        float waitTime = 0;
                        if(level == 8 && chapter == 1)
                        {
                            GameManager.Instance.summonDaveBoss();
                            waitTime = 2.1f;
                        }
                        // 「准备 好 开始」动画
                        DOVirtual.DelayedCall(waitTime, () =>
                        {
                            if (!TestManager.Instance.取消准备好开始动画)
                            {
                                GameObject.Instantiate(dm.zbhks, new Vector3(0, 0, 0), Quaternion.identity);
                            }
                            DOVirtual.DelayedCall(TestManager.Instance.取消准备好开始动画 ? 0.01f : 1.9f, () =>
                            {
                                bgm.play(true);
                                GameManager.Instance.gameStart(chapter, level);
                                DOVirtual.DelayedCall(5f, () =>
                                {
                                    if (DialogManager.Instance.breakScreenEffect != null) DialogManager.Destroy(DialogManager.Instance.breakScreenEffect);
                                });
                            });
                        });
                    });
                });
            });
        }
        /// <summary>
        /// 检测物体内部所有物体的SpriteRenderer
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static SpriteRenderer[] getAllSR(this GameObject obj)
        {
            SpriteRenderer[] sr = obj.GetComponentsInChildren<SpriteRenderer>(true);
            if (obj.transform.childCount != 0)
            {
                List<SpriteRenderer> sr2 = sr.ToList();
                for (int i = 0; i < obj.transform.childCount; i++)
                {
                    sr2.AddRange(getAllSR(obj.transform.GetChild(i).gameObject).ToList());
                }
                return sr2.ToArray();
            }
            else return sr;
        }
        /// <summary>
        /// 找到所有Cell
        /// </summary>
        /// <returns></returns>
        public static List<Cell> findAllCells()
        {
            GameObject[] objs = GameObject.FindGameObjectsWithTag("Cell");
            List<Cell> cells = new List<Cell>();
            foreach(GameObject obj in objs)
            {
                if (obj == null || obj.GetComponent<Cell>() == null) continue;
                Cell cell = obj.GetComponent<Cell>();
                cells.Add(cell);
            }
            return cells;
        }
        /// <summary>
        /// 根据阵营找到所有cell
        /// </summary>
        /// <returns></returns>
        public static List<Cell> findAllCells(EntityGroup group)
        {
            GameObject[] objs = GameObject.FindGameObjectsWithTag("Cell");
            List<Cell> cells = new List<Cell>();
            foreach (GameObject obj in objs)
            {
                if (obj == null || obj.GetComponent<Cell>() == null) continue;
                Cell cell = obj.GetComponent<Cell>();

                if (group == EntityGroup.friend)
                {
                    if (cell.cellArea != 1) continue;
                }
                else
                {
                    if (cell.cellArea != 2 && cell.cellArea != 3) continue;
                }

                cells.Add(cell);
            }
            return cells;
        }
        /// <summary>
        /// 根据Area找到所有Cell
        /// </summary>
        /// <returns></returns>
        public static List<Cell> findAllCellsByArea(int cellArea)
        {
            GameObject[] objs = GameObject.FindGameObjectsWithTag("Cell");
            List<Cell> cells = new List<Cell>();
            foreach (GameObject obj in objs)
            {
                if (obj == null || obj.GetComponent<Cell>() == null) continue;
                Cell cell = obj.GetComponent<Cell>();
                if (cell.cellArea != cellArea) continue;

                cells.Add(cell);
            }
            return cells;
        }
        /// <summary>
        /// 通过Id找到格子
        /// </summary>
        /// <param name="cellId"></param>
        /// <returns></returns>
        public static Cell findCellById(int cellId)
        {
            foreach(var cell in findAllCells())
            {
                if (cellId == cell.ID) return cell;
            }
            return null;
        }
        /// <summary>
        /// 找到卡牌
        /// </summary>
        /// <param name="entityType"></param>
        /// <returns></returns>
        public static Card findCardByEntityType(EntityType entityType)
        {
            foreach (var card in CardManager.Instance.allCards)
            {
                if (card.entityType == entityType) return card;
            }
            return null;
        }
        /// <summary>
        /// 找到所有实体 不包括Tower的实体和Home
        /// </summary>
        /// <returns></returns>
        public static List<Entity> findAllEntities()
        {
            GameObject[] objs = GameObject.FindGameObjectsWithTag("Entity");
            List<Entity> entities = new List<Entity>();
            foreach(GameObject obj in objs)
            {
                if (obj.GetComponent<Entity>() == null) continue;
                Entity entity = obj.GetComponent<Entity>();
                if (entity.hasParent) continue;
                entities.Add(entity);
            }
            return entities;
        }
        /// <summary>
        /// 获取该队伍全部实体 不包括Tower和Home
        /// </summary>
        /// <returns></returns>
        public static List<Entity> findAllEntitiesByGroup(EntityGroup group)
        {
            GameObject[] objs = GameObject.FindGameObjectsWithTag("Entity");
            List<Entity> entities = new List<Entity>();
            foreach (GameObject obj in objs)
            {
                if (obj.GetComponent<Entity>() == null) continue;
                Entity entity = obj.GetComponent<Entity>();
                if (entity.hasParent || entity.entityGroup != group) continue;
                entities.Add(entity);
            }
            return entities;
        }
        /// <summary>
        /// 找到所有Tower 和 Home
        /// </summary>
        /// <returns></returns>
        public static List<GameObject> findAllTowerAndHome()
        {
            GameObject[] objs1 = GameObject.FindGameObjectsWithTag("Home");
            List<GameObject> objs = new List<GameObject>();
            foreach (GameObject obj in objs1)
            {
                objs.Add(obj);
            }
            GameObject[] objs2 = GameObject.FindGameObjectsWithTag("Tower");
            foreach (GameObject obj in objs2)
            {
                objs.Add(obj);
            }
            return objs;
        }
        /// <summary>
        /// 给礼物(卡牌等物品)
        /// </summary>
        /// <param name="item"></param>
        public static void gift(Item item, Vector3 pos, bool playWinMusic = false)
        {
            GameObject gift = GameObject.Instantiate(item.gameObject, pos, Quaternion.identity);
            gift.GetComponent<Item>().playWinMusic = playWinMusic;
        }
        /// <summary>
        /// 给金币
        /// </summary>
        /// <param name="item"></param>
        /// <param name="count"></param>
        public static void giveCoinBag(Item item, int count, Vector3 pos, bool playWinMusic = false)
        {
            Sounds.coin_click.play();
            GameObject gift = GameObject.Instantiate(item.gameObject, pos, Quaternion.identity);
            gift.GetComponent<CoinBag>().addCoinCount = count;
            gift.GetComponent<Item>().playWinMusic = playWinMusic;
        }
        /// <summary>
        /// 掉落金币
        /// </summary>
        /// <param name="pos">位置</param>
        /// <param name="time">次数</param>
        public static void summonCoin(Vector3 pos,int time)
        {
            for (int i = 0; i < time; i++)
            {
                GameObject.Instantiate(CoinManager.Instance.coinPrefebs[0], pos, Quaternion.identity);
            }
        }
        /// <summary>
        /// 获取实体碰撞箱位置
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static Vector3 getEntityBoxColliderPos(this Entity entity)
        {
            if (entity == null) return Vector3.zero;
            Vector2 colliderPos2 = entity.boxCollider.bounds.center;
            Vector3 currentPos = new Vector3(colliderPos2.x, colliderPos2.y, entity.transform.position.z);
            return currentPos;
        }
        /// <summary>
        /// 检查端口是否可用
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public static bool IsPortAvailable(int port)
        {
            try
            {
                // 创建一个TcpListener来绑定到指定端口
                var listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                listener.Stop();
                return true; // 端口可用
            }
            catch (SocketException)
            {
                return false; // 端口被占用
            }
        }
        /// <summary>
        /// 通过ID寻找实体
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public static Entity findEntityByID(int ID)
        {
            foreach(Entity entity in findAllEntities())
            {
                if (entity.GetInstanceID() == ID) return entity;
            }
            return null;
        }
        /// <summary>
        /// 检测实体是否越界,现在只写了X坐标
        /// </summary>
        /// <param name="entity"></param>
        public static void checkAndFixEntityPos(Entity entity)
        {
            Vector3 pos = entity.transform.position;
            if(pos.x < -8) pos.x = 8;
            if(pos.x > 8) pos.x = 8;
            entity.transform.position = pos;
        }
        /// <summary>
        /// 通过ID寻找格子
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static Cell getCellById(int id)
        {
            foreach (var cell in GameObject.FindObjectsOfType<Cell>())
            {
                if (cell.ID == id)
                {
                    return cell;
                }
            }
            return null;
        }
        /// <summary>
        /// 计算相对格子ID
        /// </summary>
        /// <param name="cellId"></param>
        /// <returns></returns>
        public static int getRelativeCellId(int cellId)
        {
            return 59 - cellId;
        }
        /// <summary>
        /// 给实体赋予ID 多人游戏
        /// </summary>
        /// <returns></returns>
        public static int createEntityId()
        {
            int ID;
            HashSet<int> existingIds = new HashSet<int>();
            foreach (Entity entity in findAllEntities())
            {
                if (entity != null)
                {
                    existingIds.Add(entity.entityID);
                }
            }
            do
            {
                ID = UnityEngine.Random.Range(0, 9999999);
            } while (existingIds.Contains(ID));

            return ID;
        }
        /// <summary>
        /// 通过ID寻找实体 包括Tower的植物和Home 多人游戏
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public static Entity findEntityByIDMultiGame(int ID)
        {
            //Entities
            foreach (Entity entity in findAllEntities())
            {
                if (entity.entityID == ID) return entity;
            }
            //Towers And Homes
            foreach (GameObject obj in findAllTowerAndHome())
            {
                Entity entity = null;
                if (obj.tag == "Home")
                {
                    entity = obj.GetComponent<Entity>();
                }
                else if(obj.tag == "Tower")
                {
                    entity = obj.transform.GetChild(2).GetComponent<Entity>();
                }
                if (entity == null) continue;
                if (entity.entityID == ID) return entity;
            }
            return null;
        }
        /// <summary>
        /// 让放置卡牌的实体默认为动画第一帧 beta
        /// </summary>
        public static void fixAnimator(this Entity entity)
        {
            entity.GetComponent<Animator>().enabled = true;
            DOVirtual.DelayedCall(0.2f, () =>
            {
                entity.GetComponent<Animator>().enabled = false;
            });
        }
        /// <summary>
        /// 显示自定义对话框
        /// </summary>
        /// <param name="showText">显示的文字</param>
        /// <param name="showTextSize">显示文字大小</param>
        /// <param name="showTextColor">显示文字颜色</param>
        /// <param name="showTextButton">按钮文字</param>
        /// <param name="showTextSizeButton">按钮文字大小</param>
        /// <param name="showTextColorButton">按钮文字颜色</param>
        public static void showDialog(string showText,float showTextSize,Color32 showTextColor, string showTextButton, float showTextSizeButton, Color32 showTextColorButton)
        {
            var d = DialogWarning.Instance;
            if (d == null)
            {
                Debug.Log("null dialog class");
                return;
            }
            d.showText = showText;
            d.fontSize = showTextSize;
            d.textColor = showTextColor;

            d.textColorButton = showTextColorButton;
            d.fontSizeButton = showTextSizeButton;
            d.showTextButton = showTextButton;
            d.openDialog();
        }
    }
}
