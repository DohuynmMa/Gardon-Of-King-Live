using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Dave_Item : Item
{
    public string itemTag;
    public GameObject starEffect;
    private void Start()
    {
        float flyRange = Random.Range(1f, 2f);
        float flyHeight = Random.Range(1f, 2f);
        transform.DOPath(new Vector3[] { new Vector3(transform.position.x - flyRange, transform.position.y + flyHeight, 0), new Vector3(transform.position.x - flyRange * 2, transform.position.y - flyHeight, 0) }, 1f, PathType.CatmullRom).SetEase(Ease.OutQuad);

    }
    public void addDave()
    {
        DataManager.Instance.data.hasDave = true;
        if (itemTag == "ITEM2")
        {
            DataManager.Instance.data.timeC1L8++;
        }
    }
    private void OnMouseDown()
    {
        addDave();
        destoryItem();
        Musics. §¿˚“Ù¿÷.play(false);
        GameManager.Instance.changeScene("GameMenu");
        Sounds.prize_click.play();
    }
    private void destoryItem()
    {
        for (int i = 0; i < 36; i++)
        {
            GameObject breakEff = GameObject.Instantiate(starEffect, transform.position, Quaternion.identity);
            breakEff.GetComponent<Animator>().speed *= 0.1f;
        }
        DataManager.Instance.savePlayerData();
        Destroy(gameObject);
    }
}
