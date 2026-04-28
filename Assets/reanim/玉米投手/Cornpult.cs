using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.Utils;
public class Cornpult : MonoBehaviour
{
    Entity entity;
    public GameObject kernal;//ÓñÃ×Á£
    public GameObject butter;//»ÆÓÍ
    public List<Sprite> bulletState;//×Óµ¯Í¼

    public Bullet nextBullet;
    public Bullet butterBullet;
    public Bullet kernalBullet;

    public int bulletTemp = 0;
    void Awake()
    {
        entity = GetComponent<Entity>();
    }
    private void Start()
    {
        bulletUpdate();
    }
    private void bulletUpdate()//¸üÐÂÌùÍ¼
    {
        if (bulletTemp == -1) return;
        if (bulletTemp == 3)
        {
            kernal.GetComponent<SpriteRenderer>().sprite = null;
            butter.GetComponent<SpriteRenderer>().sprite = bulletState[1];
            nextBullet = butterBullet;
        }
        else
        {
            butter.GetComponent<SpriteRenderer>().sprite = null;
            kernal.GetComponent<SpriteRenderer>().sprite = bulletState[0];
            nextBullet = kernalBullet;
        }
    }
    private void cornShoot()//anim
    {
        entity.shoot(nextBullet);
        bulletUpdate();
    }
    public void syncBulletByPacket(int syncTemp)
    {
        if (syncTemp == 3)
        {
            kernal.GetComponent<SpriteRenderer>().sprite = null;
            butter.GetComponent<SpriteRenderer>().sprite = bulletState[1];
            nextBullet = butterBullet;
        }
        else
        {
            butter.GetComponent<SpriteRenderer>().sprite = null;
            kernal.GetComponent<SpriteRenderer>().sprite = bulletState[0];
            nextBullet = kernalBullet;
        }
    }
}
