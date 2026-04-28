using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CoinBag : Item
{
    public string itemTag;
    public int addCoinCount;
    public GameObject coinEffect;
    public bool gameWin;
    void Start()
    {
        if (itemTag == "COIN2") DOVirtual.DelayedCall(20f / DataManager.Instance.data.gameSpeed, () =>
        {
            Destroy(gameObject);
        });
        float flyRange = Random.Range(1f, 2f);
        float flyHeight = Random.Range(1f, 2f);
        transform.DOPath(new Vector3[] { new Vector3(transform.position.x - flyRange, transform.position.y + flyHeight, 0), new Vector3(transform.position.x - flyRange * 2, transform.position.y - flyHeight, 0) }, 1f, PathType.CatmullRom).SetEase(Ease.OutQuad);
    }
    public void addCoin()
    {
        if (coinEffect == null) return;
        CoinManager.Instance.changeCoin(addCoinCount);
        if (gameWin)
        {
            Musics. §¿˚“Ù¿÷.play(false);
            GameManager.Instance.changeScene("GameMenu");
        }
    }
    private void OnMouseDown()
    {
        addCoin();
        destoryItem();
        Sounds.coin_click.play();
    }
    private void destoryItem()
    {
        for (int i = 0; i < 28; i++)
        {
            GameObject breakEff = GameObject.Instantiate(coinEffect, transform.position, Quaternion.identity);
            breakEff.GetComponent<Animator>().speed *= 0.2f;
        }
        Destroy(gameObject);
    }
}
