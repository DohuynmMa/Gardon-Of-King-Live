using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System;
public class CardManager : MonoBehaviour
{
    public static CardManager Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        loadCardData();
    }
    public List<Card> allCards;
    public List<Card> cardList;
    public List<Card> cardEnable;
    public List<Card> cardWaiting;
    public List<Card> battleCardList;

    public static Card getCardByTag(string cardTag)
    {
        foreach (var card in Instance.allCards)
        {
            if (card.cardTag == cardTag)
            {
                return card;
            }
        }
        Debug.Log("找不到卡片 " + cardTag);
        return null;
    }
    //游戏外设置
    private void loadCardData()
    {
        DOVirtual.DelayedCall(0.2f, () =>
        {
            cardList = DataManager.Instance.data.cardList;
        });
    }
    public void setCard()
    {
        if (SceneManager.GetActiveScene().name != "GameMenu") return;
        foreach (Card card in DataManager.Instance.data.cardBag)
        {
            Card currentCard = GameObject.Instantiate(card,transform.position,Quaternion.identity);
            currentCard.TransitionsToReady();
            currentCard.transform.SetParent(DialogPFW.Instance.cardBagUI.transform);
            currentCard.GetComponent<SetCardList>().movePosFirst();
            currentCard.GetComponent<RectTransform>().localScale *= 1.4f;
        }
        foreach (Card card in cardList)
        {
            Card currentCard = GameObject.Instantiate(card, transform.position, Quaternion.identity);
            currentCard.TransitionsToReady();
            currentCard.transform.SetParent(DialogPFW.Instance.cardBagUI.transform);
            currentCard.GetComponent<SetCardList>().movePosFirst();
            currentCard.GetComponent<RectTransform>().localScale *= 1.4f;
        }
        checkCard();
    }
    public void setTowerCard(List<Card> totalCardList)
    {
        if (SceneManager.GetActiveScene().name != "GameMenu") return;
        foreach (Card card in totalCardList)
        {
            Card currentCard = GameObject.Instantiate(card, transform.position, Quaternion.identity);
            currentCard.TransitionsToReady();
            currentCard.transform.SetParent(DialogPFW.Instance.cardBagUI.transform);
            currentCard.GetComponent<SetCardList>().movePosFirst();
            currentCard.GetComponent<RectTransform>().localScale *= 1.4f;
        }
        washTowerCard(totalCardList);
    }
    public void stopSetCard()
    {
        GameObject[] cards = GameObject.FindGameObjectsWithTag("Card");
        foreach (GameObject card in cards)
        {
            Destroy(card);
        }
    }
    public void washCard()
    {
        GameObject[] cards = GameObject.FindGameObjectsWithTag("Card");
        foreach (GameObject card in cards)
        {
            card.GetComponent<SetCardList>().movePos();
        }
    }
    public void washTowerCard(List<Card> totalCardList)
    {
        GameObject[] cards = GameObject.FindGameObjectsWithTag("Card");
        foreach (GameObject card in cards)
        {
            card.GetComponent<SetCardList>().movePosTower(totalCardList);
        }
    }
    public void checkCard()
    {
        cardList = new HashSet<Card>(cardList).ToList();
        DataManager.Instance.data.cardBag = new HashSet<Card>(DataManager.Instance.data.cardBag).ToList();
        bool changed = false;
        if(cardList.Count != 8)
        {
            DataManager.Instance.data.cardBag.AddRange(cardList);
            cardList.Clear();
            int count = Math.Min(8, DataManager.Instance.data.cardBag.Count);
            cardList.AddRange(DataManager.Instance.data.cardBag.Take(count));
            DataManager.Instance.data.cardBag.RemoveRange(0, count);
            changed = true;
        }
        foreach (Card card in cardList)
        {
            for (int i = DataManager.Instance.data.cardBag.Count - 1; i >= 0; i--)
            {
                Card card1 = DataManager.Instance.data.cardBag[i];
                if (card1.cardTag == card.cardTag)
                {
                    DataManager.Instance.data.cardBag.Remove(card);
                    changed = true;
                }
            }
        }
        if (changed)
        {
            washCard();
            DataManager.Instance.data.cardList = cardList;
            DataManager.Instance.savePlayerData();
        }
    }
    public void addCardToList(Card card)
    {
        if (DataManager.Instance.data.cardBag.Contains(card) && !cardList.Contains(card))
        {
            cardList.Add(card);
            DataManager.Instance.data.cardList = cardList;
            DataManager.Instance.data.cardBag.Remove(card);
        }
        else print("failed");
    }
    public void removeCardFromList(Card card)
    {
        if (cardList.Contains(card))
        {
            cardList.Remove(card);
            DataManager.Instance.data.cardList = cardList;
            DataManager.Instance.data.cardBag.Add(card);
        }
        else print("failed");
    }
    public bool onCardList(Card card)
    {
        if (cardList.Contains(card))
        {
            return true;
        }
        else return false;
    }
    public bool hasCard(EntityType entityType)
    {
        List<Card> allCards = new List<Card>(DataManager.Instance.data.cardList);
        allCards.AddRange(DataManager.Instance.data.cardBag);
        foreach (Card card in allCards)
        {
            if (card.entityType == entityType) return true;
        }
        return false;
    }
}
