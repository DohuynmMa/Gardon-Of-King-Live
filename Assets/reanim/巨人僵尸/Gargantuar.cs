using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Assets.Scripts.Utils;
public class Gargantuar : GiantEntity
{
    private Entity entity;
    private Animator anim;
    private bool hurt1;
    private bool hurt2;
    public List<Sprite> weapons; // ÎäÆ÷ÌùÍ¼±í
    public GameObject weapon; // ÎäÆ÷
    public List<GameObject> imp; // Ğ¡¹íÆ÷¹Ù
    public zabieEffect zabiePrefeb;// ÔÒ±ñÌØĞ§prefeb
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
        weapon.GetComponent<SpriteRenderer>().sprite = weapons[Utils.scene == "Game_MultiPlayer" ? 0 : Random.Range(0, weapons.Count)];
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
        if (entity.hitpoint <= entity.maxHitpoint * 0.3f && !hurt2)
        {
            anim.SetTrigger("hurt2");
            hurt2 = true;
        }
        else if (entity.hitpoint <= entity.maxHitpoint * 0.6f && !hurt1!)
        {
            anim.SetTrigger("hurt1");
            hurt1 = true;
        }
        if (entity.hitpoint <= entity.maxHitpoint * 0.5f && !hasThrowSon)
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
            Sounds.¶ªĞ¡¹íÒôĞ§.playWithPitch();
        });
        anim.SetTrigger("ThrowSon");
    }
    private void zabie()
    {
        if (entity.aim == null) return;
        CameraManager.Instance.shake(0.1f);
        Sounds.ÔÒ±ñ.playWithPitch();
        float damage = entity.damage;
        if (entity.aim.hasParent || entity.aim.tag == "Home") damage *= (1f / 3f);
        
        if (entity.aim.changeHitpoint(damage,null,entity))
        {
            if (entity.aim.hasParent || entity.aim.tag == "Home") return;
            Vector2 colliderPos2 = entity.aim.GetComponent<BoxCollider2D>().bounds.center;
            Vector3 aimCoPos = new Vector3(colliderPos2.x, colliderPos2.y, 0);
            zabiePrefeb.type = entity.aim.entityType;
            GameObject zabieEffect = GameObject.Instantiate(zabiePrefeb.gameObject, aimCoPos, Quaternion.identity);
            Sounds.½©Ê¬³Ô.playWithPitch(Random.Range(0.75f, 0.9f));
        }
    }
    private void dieShake()//ËÀÍöÒıÆğCameraÕğ¶¯
    {
        CameraManager.Instance.shake(0.1f);
        Sounds.ÔÒ±ñ.playWithPitch();
    }
    private void startDie()//ËÀÍöÇ°½ĞÉù
    {
        Sounds.¾ŞÈË½©Ê¬Ç÷ÊÆ.playWithPitch();
    }
}
