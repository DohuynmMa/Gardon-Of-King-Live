using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;
using UnityEngine.AI;
using Assets.Scripts.Utils;
public class AI_Manager : MonoBehaviour
{
    public static AI_Manager Instance { get; private set; }
    public int difficult;
    public List<Card> aiCardList;
    public List<Card> aiCardEnable;
    public List<Card> aiCardWaiting;
    public List<Cell> cellList;
    public List<Cell> cellListFar;
    public Cell placeCell;

    private float refreshCardTimer;
    private float refreshDifficultTimer;
    private void Awake()
    {
        Instance = this;
    }
    public void setAI()
    {
        cellList.Clear();
        cellList = Utils.findAllCells(EntityGroup.enemy);
        cellListFar = Utils.findAllCells(EntityGroup.friend);
        aiCardEnable.Clear();
        aiCardWaiting.Clear();
        int cardOrder = 5;
        for (int i = 0; i < 4; i++)
        {
            int temp = UnityEngine.Random.Range(0, aiCardList.Count);
            if (aiCardEnable.Contains(aiCardList[temp]))
            {
                i--;
            }
            else
            {
                aiCardList[temp].cardOrder = cardOrder;
                cardOrder++;
                aiCardEnable.Add(aiCardList[temp]);
            }
        }
        List<Card> cardWaitingTemp = aiCardList.Except(aiCardEnable).ToList();
        cardOrder = 1;
        aiCardWaiting = cardWaitingTemp.ToList();
        for (int i = 0; i < cardWaitingTemp.Count; i++)
        {
            Card card = cardWaitingTemp[i];
            card.cardOrder = cardOrder;
            aiCardWaiting[4 - cardOrder] = card;
            cardOrder++;
        }
    }
    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "Game_Infinite")
        {
            refreshCardTimer += Time.deltaTime;
            if (refreshCardTimer >= 30)
            {
                refreshCardTimer = 0;
                refreshCardList();
            }
            refreshDifficultTimer += Time.deltaTime;
            if(refreshDifficultTimer >= 1f)
            {
                refreshDifficultTimer = 0;
                updateDifficult();
            }
        }
        think();
    }
    public void refreshCardList()//AI刷新卡组,仅限尸潮如水模式
    {
        updateCardBagWithLevel();
        aiCardEnable.Clear();
        aiCardWaiting.Clear();
        aiCardList.Clear();
        for (int i = 0; i < 8; i++)
        {
            int temp = UnityEngine.Random.Range(0, GameManager.Instance.aiCardBagSRCS.Count);
            if (aiCardList.Contains(GameManager.Instance.aiCardBagSRCS[temp]))
            {
                i--;
            }
            else
            {
                aiCardList.Add(GameManager.Instance.aiCardBagSRCS[temp]);
            }
        }
        int cardOrder = 5;
        for (int i = 0; i < 4; i++)
        {
            int temp = UnityEngine.Random.Range(0, aiCardList.Count);
            if (aiCardEnable.Contains(aiCardList[temp]))
            {
                i--;
            }
            else
            {
                aiCardList[temp].cardOrder = cardOrder;
                cardOrder++;
                aiCardEnable.Add(aiCardList[temp]);
            }
        }
        List<Card> cardWaitingTemp = aiCardList.Except(aiCardEnable).ToList();
        cardOrder = 1;
        aiCardWaiting = cardWaitingTemp.ToList();
        for (int i = 0; i < cardWaitingTemp.Count; i++)
        {
            Card card = cardWaitingTemp[i];
            card.cardOrder = cardOrder;
            aiCardWaiting[4 - cardOrder] = card;
            cardOrder++;
        }
    }
    private void think()
    {
        attackPlayer();
    }
    private void attackPlayer()
    {
        Card card = findMaxSunCard();
        if (card == null) return;
        if (card.needSunPoint > SunManager.Instance.enemySunPoint) return;
        if (placeCell == null)
        {
            placeCell = cellList[UnityEngine.Random.Range(0, cellList.Count)];
            return;
        }
        if (card.entityType == EntityType.SunFlower && placeCell.cellArea != 3)
        {
            placeCell = cellList[UnityEngine.Random.Range(0, cellList.Count)];
            return;
        }
        else if (card.entityType == EntityType.WallNut && placeCell.cellArea != 2)
        {
            placeCell = cellList[UnityEngine.Random.Range(0, cellList.Count)];
            return;
        }
        else if (card.entityType == EntityType.MinerZombie || card.entityType == EntityType.MinerZombie2)
        {
            placeCell = cellListFar[UnityEngine.Random.Range(0, cellListFar.Count)];
        }
        else if (card.entityType.isZombie())
        {
            if (placeCell.cellArea != 2 && !isAllCellsFull(2))
            {
                placeCell = cellList[UnityEngine.Random.Range(0, cellList.Count)];
                return;
            }

        }
        if (placeCell.currentEntity != null)
        {
            placeCell = null;
            return;
        }

        useCard(card);
    }
    private void useCard(Card card)
    {
        if (card == null || placeCell == null) return;
        Entity entityPrefeb = HandManager.Instance.getEntityPrefeb(card.entityType);
        if (entityPrefeb == null) return;
        NavMeshHit hit;
        Entity currentEntity;
        if (NavMesh.SamplePosition(transform.position, out hit, 1.0f, NavMesh.AllAreas))
        {
            currentEntity = Instantiate(entityPrefeb, hit.position, Quaternion.identity);
        }
        else
        {
            currentEntity = null;
            print("null Nav");
            return;
        }

        if (UnityEngine.Random.Range(0, 31 - (difficult - 10) * 5) == 1 && SceneManager.GetActiveScene().name == "Game_Infinite")
        {
            print("golden!!!");
            currentEntity.golden = true;//概率GOLDEN
        }
        bool isSuccess = placeCell.addEntityDirectly(currentEntity, EntityGroup.enemy);
        if (isSuccess)
        {
            placeCell = null;
            SunManager.Instance.changeEnemySun(card.needSunPoint * -1);
            allCardOrderChange();
            transitionToWaiting(card);
        }
        else currentEntity.entityDie();
    }
    private void allCardOrderChange()
    {
        transitionToEnable(aiCardWaiting[0]);
    }
    public void transitionToWaiting(Card card)
    {
        if (card == null) return;
        aiCardWaiting.Add(card);
        aiCardEnable.Remove(card);
    }
    public void transitionToEnable(Card card)
    {
        if (card == null) return;
        aiCardWaiting.Remove(card);
        aiCardEnable.Add(card);
    }

    private Card findMaxSunCard()
    {
        float maxSun = 0;
        Card maxCard = null;
        foreach(Card card in aiCardEnable)
        {
            if (!enableAllBuilding())//防止卡槽全部是建筑,卡死
            {
                if (HandManager.Instance.getEntityPrefeb(card.entityType).moveSpeed == 0) continue;//防止进攻的时候放一堆建筑
            }
            if (card.needSunPoint > maxSun)
            {
                maxSun = card.needSunPoint;
                maxCard = card;
            }
            return maxCard;
        }
        return null;
    }
    private Card findCard()
    {
        foreach (Card card in aiCardEnable)
        {
            if (card.needSunPoint <= SunManager.Instance.enemySunPoint)
            {
                return card;
            }
        }
        return null;
    }
    private bool enableAllBuilding()//卡槽是否全是建筑?
    {
        foreach (Card card in aiCardEnable)
        {
            if (HandManager.Instance.getEntityPrefeb(card.entityType).moveSpeed != 0)
            {
                return true;
            }
        }
        return false;
    }
    //SRCS
    public Card aiFindCard(EntityType entityType)//AI从总背包找卡牌(升级难度)
    {
        List<Card> allCards = GameManager.Instance.aiCardTotalBagSRCS;
        foreach (Card card in allCards)
        {
            if (card.entityType == entityType) return card;
        }
        return null;
    }
    public void updateCardBagWithLevel()//(随着等级更新难度)
    {
        int nowLevel = DataManager.Instance.data.towerLevel;

        if (nowLevel > 1)//lv2
        {
            aiAddZombieCardSRCS(EntityType.ConeZombie);
            aiAddZombieCardSRCS(EntityType.BucketZombie);
        }
        if (nowLevel > 2)//lv3
        {
            aiAddZombieCardSRCS(EntityType.Gargantuar);
        }
        if (nowLevel > 3)//lv4
        {
            aiAddZombieCardSRCS(EntityType.GoblinGargantuar);
            aiAddZombieCardSRCS(EntityType.GoblinImp);
        }
        if (nowLevel > 4)//lv5
        {
            aiAddZombieCardSRCS(EntityType.MinerZombie);
            aiAddZombieCardSRCS(EntityType.PaperZombie);
        }
        if (nowLevel > 5)//lv6
        {
            aiAddZombieCardSRCS(EntityType.MinerZombie2);
            aiAddZombieCardSRCS(EntityType.MakeupZombie);
        }
    }
    public void updateDifficult()//(随着等级更新难度)
    {
        float score = DataManager.Instance.data.scoreSRCS;
        var gm = GameManager.Instance;

        if (score.between(100,500))
        {
            difficult = 1;
            gm.entityLimit = 10;
        }
        else if (score.between(500, 1000))
        {
            difficult = 2;
            if(DataManager.Instance.data.towerLevel < 2) DialogKingShopUpgrade.Instance.upgradeTower();//lv2
        }
        else if (score.between(1000, 2000))
        {
            difficult = 3;
        }
        else if (score.between(2000, 5000))
        {
            difficult = 4;
            if (DataManager.Instance.data.towerLevel < 3) DialogKingShopUpgrade.Instance.upgradeTower();//lv3
        }
        else if (score.between(5000, 10000))
        {
            difficult = 5;
        }
        else if (score.between(10000, 20000))
        {
            difficult = 6;
            if (DataManager.Instance.data.towerLevel < 4) DialogKingShopUpgrade.Instance.upgradeTower();//lv4
        }
        else if (score.between(20000, 30000))
        {
            difficult = 7;
        }
        else if (score.between(30000, 50000))
        {
            difficult = 8;
            if (DataManager.Instance.data.towerLevel < 5) DialogKingShopUpgrade.Instance.upgradeTower();//lv5
        }
        else if (score.between(50000, 100000))
        {
            difficult = 9;
        }
        else if (score.between(100000, 150000))
        {
            difficult = 10;
            if (DataManager.Instance.data.towerLevel < 6) DialogKingShopUpgrade.Instance.upgradeTower();//lv6
        }
        else if (score.between(150000, 200000))
        {
            difficult = 11;
        }
        if (score.between(200000, 500000))
        {
            difficult = 12;
            //todo lv7
        }
        if (score.between(500000, 1000000))
        {
            difficult = 13;
        }
        if (score >= 1000000)
        {
            difficult = 14;
        }
    }
    private void aiAddZombieCardSRCS(EntityType type)
    {
        var gm = GameManager.Instance;
        Card card = aiFindCard(type);
        if (card != null)
        {
            if (!gm.aiCardBagSRCS.Contains(card)) gm.aiCardBagSRCS.Add(card);
        }
    }
    private bool isAllCellsFull(int cellArea)
    {
        foreach(Cell cell in Utils.findAllCellsByArea(cellArea))
        {
            if(cell == null) continue;
            if(cell.cellArea != cellArea) continue;
            if(cell.currentEntity == null) return false;
        }
        return true;
    }
}
