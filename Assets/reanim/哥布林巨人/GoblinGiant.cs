using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Assets.Scripts.Utils;
public class GoblinGiant : GiantEntity
{
    private Entity entity;
    private Animator anim;
    private bool hurt1;
    private bool hurt2;
    public AudioClip attackSound; // 攻击音效
    public AudioClip dieSound;
    public AudioClip impSound;//丢小鬼
    public AudioClip shakeSound;
    public List<GameObject> imp;//小鬼器官
    private void Awake()
    {
        entity = GetComponent<Entity>();
        anim = GetComponent<Animator>();
        hasSon = true;
        hasThrowSon = false;
        hurt1 = false;
        hurt2 = false;
    }
    private void Start()
    {
        for (int i = 0; i < transform.GetChild(0).childCount; i++)
        {
            Transform childTransform = transform.GetChild(0).GetChild(i);
            if (childTransform.CompareTag("Gar_Imp"))
            {
                imp.Add(childTransform.gameObject);
            }
        }
    }
    private void Update()
    {
        if(entity.hitpoint <= entity.maxHitpoint * 0.3f && !hurt2)
        {
            anim.SetTrigger("hurt2");
            hurt2 = true;
        }
        else if(entity.hitpoint <= entity.maxHitpoint * 0.6f && !hurt1!)
        {
            anim.SetTrigger("hurt1");
            hurt1 = true;
        }
        if(entity.hitpoint <= entity.maxHitpoint * 0.5f && !hasThrowSon)
        {
            hasThrowSon = true;
            throwSon();
        }
        if (!hasSon)
        {
            foreach(GameObject obj in imp)
            {
                obj.SetActive(false);
            }
        }

    }
    private void throwSon()
    {
        if (entity.hitpoint <= 0) return;
        DOVirtual.DelayedCall(0.6f, () =>
        {
            Sounds.丢小鬼音效.playWithPitch();
        });
        anim.SetTrigger("ThrowSon");
    }
    private void pushback()
    {
        if (entity.aim == null) return;
        Sounds.哥布林戳人音效.playWithPitch();
        if (entity.aim.hasParent || entity.aim.tag == "Home") entity.aim.changeHitpoint(entity.damage);
        else
        {
            entity.aim.changeHitpoint(entity.damage,null,entity);
            bool canPushback = entity.aim.transform.position.x < 8f && entity.aim.transform.position.x > -8f && entity.aim.GetComponent<BossDave>() == null && entity.aim.GetComponent<BossDave2>() == null;
            if(canPushback) entity.aim.transform.position = new Vector3(entity.aim.transform.position.x + (entity.transform.localScale.x >= 0 ? -0.5f : 0.5f), entity.aim.transform.position.y, entity.aim.transform.position.z);
            else Utils.checkAndFixEntityPos(entity.aim);
        }
    }
    private void dieShake()//死亡引起Camera震动
    {
        CameraManager.Instance.shake(0.1f);
        Sounds.砸瘪.playWithPitch();
    }
    private void startDie()//死亡前叫声
    {
        Sounds.巨人僵尸趋势.playWithPitch();
    }
}
