using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class NewCard : Item
{
    public string itemTag;
    public Card addCardPrefeb;
    public GameObject starEffect;
    public bool gameWin;//是否导致游戏胜利?
    public bool choujiang;//是否抽奖结束?
    void Start()
    {
        float flyRange = Random.Range(1f, 2f);
        float flyHeight = Random.Range(1f, 2f);
        transform.DOPath(new Vector3[] { new Vector3(transform.position.x - flyRange, transform.position.y + flyHeight, 0), new Vector3(transform.position.x - flyRange * 2, transform.position.y - flyHeight, 0) }, 1f, PathType.CatmullRom).SetEase(Ease.OutQuad);
    }
    public void addCard()
    {
        if (addCardPrefeb == null) return;
        //判断新手,删除试用卡,替换正式卡
        if(DataManager.Instance.data.cardCount < 8)
        {
            DataManager.Instance.data.cardList.Remove(DataManager.Instance.data.cardList[2]);
            DataManager.Instance.data.cardList.Add(addCardPrefeb);
            if (itemTag == "C1")
            {
                DataManager.Instance.data.timeC1L1++;
            }
            else if (itemTag == "C2")
            {
                DataManager.Instance.data.timeC1L2++;
            }
            else if (itemTag == "C3")
            {
                DataManager.Instance.data.timeC1L3++;
            }
            else if (itemTag == "C11")
            {
                DataManager.Instance.data.timeC1L5++;
            }
            else if (itemTag == "C12")
            {
                DataManager.Instance.data.timeC1L6++;
            }
            else if (itemTag == "C13")
            {
                DataManager.Instance.data.timeC1L7++;
            }
        }
        //正常情况添加卡
        else
        {
            if (DataManager.Instance.data.cardList.Count < 8)
            {
                if (!DataManager.Instance.data.cardList.Contains(addCardPrefeb) && !DataManager.Instance.data.cardBag.Contains(addCardPrefeb))
                {
                    DataManager.Instance.data.cardList.Add(addCardPrefeb);
                }
            }
            else
            {
                if (!DataManager.Instance.data.cardList.Contains(addCardPrefeb) && !DataManager.Instance.data.cardBag.Contains(addCardPrefeb))
                {
                    DataManager.Instance.data.cardBag.Add(addCardPrefeb);
                }
            }
        }
        DataManager.Instance.data.cardCount++;


    }
    private void OnMouseDown()
    {
        addCard();
        destoryItem();
        if (gameWin)
        {
            Musics.胜利音乐.play(false);
            GameManager.Instance.changeScene("GameMenu");
        }
        AchievementManager.Instance.hasDropItem = false;
        Sounds.prize_click.play();
    }
    private void destoryItem()
    {
        for (int i = 0; i < 36; i++)
        {
            GameObject breakEff = Instantiate(starEffect, transform.position, Quaternion.identity);
            breakEff.GetComponent<Animator>().speed *= 0.1f;
        }
        DataManager.Instance.savePlayerData();
        Destroy(gameObject);
    }
}
