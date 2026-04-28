using System.Collections.Generic;
using UnityEngine;

public class MakeupZombie : ArmorEntity
{
    private Entity entity;//僵尸套着的实体组件
    public bool hasArm = true;
    public bool hasHead = true;
    public bool hasAngry = false;
    private float healTimer;


    public GameObject armPrefeb1;//掉手特效
    public GameObject armPrefeb2;//掉手特效
    public GameObject headPrefeb;//掉头特效
    public GameObject armorPrefeb;//掉防具特效
    public zabieEffect zabiePrefab;//掉防具特效
    public GameObject allObj;
    public BombEffect bombPrefab;
    public List<Sprite> headSprites;//0:正常 1:红温

    public GameObject armor;//防具


    private float shoutTime;//吼叫间隔
    private float shoutTimer;
    public bool isShout;

    private void Awake()
    {
        entity = GetComponent<Entity>();
    }
    private void Start()
    {
        shoutTime = Random.Range(8f, 12f);
    }

    private void Update()
    {
        healTimer += Time.deltaTime;
        if (healTimer >= 1.5f)
        {
            entity.agent.enabled = false;
            entity.agent.enabled = true;
            healTimer = 0;
        }
        if (hasArmor)
        {
            if (armorHp <= 0)
            {
                fallArmor();
                entity.hpBarInner.fillAmount = 1;
            }
        }
        if (entity.hitpoint <= 5 && hasArm)
        {
            fallArm();
        }
        if (entity.hitpoint <= 0 && hasHead)
        {
            hideHead();
        }
        if (isShout)
        {
            shoutTimer += Time.deltaTime;
            if (shoutTimer >= shoutTime && entity.hitpoint > 0)
            {
                shoutTimer = 0;
                shoutTime = Random.Range(6f, 12f);
                shout();
            }
        }
        updateHpBarSprite();
    }

    private void shout()//todo
    {
        
    }
    private void playSound(int ID)//ANIMATION
    {
        SoundsManager.playSounds(ID);
    }
    private void updateHpBarSprite()
    {
        if (hasArmor)
        {
            if (entity.entityGroup == EntityGroup.friend)
            {
                entity.hpBarInner.sprite = ImageManager.Instance.hpBarImages[10];
            }
            else
            {
                entity.hpBarInner.sprite = ImageManager.Instance.hpBarImages[11];
            }
        }
        else
        {
            if (entity.entityGroup == EntityGroup.friend)
            {
                entity.hpBarInner.sprite = ImageManager.Instance.hpBarImages[2];
            }
            else
            {
                entity.hpBarInner.sprite = ImageManager.Instance.hpBarImages[3];
            }
        }
    }
    private void fallArm()
    {
        transform.GetChild(0).Find("Zombie_outerarm_lower").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_outerarm_hand").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_outerarm_upper").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("狂暴小臂").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("狂暴上臂").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("断臂").gameObject.SetActive(true);
        hasArm = false;
        Sounds.僵尸丢手.play();
        Vector3 currentPos = transform.position;//调节的位置
        currentPos.x -= 0.1f;
        GameObject fallArm = Instantiate(!hasAngry ? armPrefeb1 : armPrefeb2, currentPos, Quaternion.identity);
    }
    private void hideHead()
    {
        transform.GetChild(0).Find("Zombie_head").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_jaw").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_head2").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("耳坠").GetComponent<SpriteRenderer>().sprite = null;
        hasHead = false;
        Sounds.僵尸丢手.play();
        Vector3 currentPos = transform.position;//调节的位置
        currentPos.y += 0.6f;
        GameObject fallHead = Instantiate(headPrefeb, currentPos, Quaternion.identity);
        fallHead.GetComponent<SpriteRenderer>().sprite = headSprites[!hasAngry ? 0 : 1];
        fallHead.transform.localScale *= hasAngry ? 1.3f : 1f;
    }
    private void fallArmor()
    {
        armor.gameObject.SetActive(false);
        armor.GetComponent<SpriteRenderer>().sprite = null;
        GetComponent<Animator>().SetTrigger("ThrowPaper");
        hasArmor = false;
        entity.moveSpeed *= 0.001f;
        entity.agent.speed = entity.moveSpeed;
        Vector3 currentPos = transform.position;//调节的位置
        currentPos.y += 0.5f;
        GameObject fallArmor = Instantiate(armorPrefeb, currentPos, Quaternion.identity);
    }
    private void transitionToAngry()
    {
        if (hasAngry) return;
        entity.moveSpeed *= 5000f;
        allObj.transform.localScale *= 1.3f;
        entity.agent.speed = entity.moveSpeed;
        entity.damage *= 1.5f;
        entity.hitTime *= 0.6f;
        hasAngry = true;
        BombEffect bombEffect = Instantiate(bombPrefab, transform.position, Quaternion.identity);
        bombEffect.damage = 5f;
        bombEffect.entity = entity;
        bombEffect.transform.localScale *= 0.7f;
    }
    private void cai()
    {
        if (entity.aim == null) return;
        CameraManager.Instance.shake(0.1f);
        Sounds.砸瘪.playWithPitch();
        float damage = 8;
        if (entity.aim.hasParent || entity.aim.tag == "Home") damage = 4;
        Vector2 colliderPos2 = entity.aim.GetComponent<BoxCollider2D>().bounds.center;
        Vector3 aimCoPos = new Vector3(colliderPos2.x, colliderPos2.y, 0);
        if (Vector3.Distance(GetComponent<BoxCollider2D>().bounds.center, aimCoPos) >= entity.range * 1.5f) return;
        if (entity.aim.changeHitpoint(damage,null,entity))
        {
            if (entity.aim.hasParent || entity.aim.tag == "Home") return;

            zabiePrefab.type = entity.aim.entityType;
            GameObject zabieEffect = Instantiate(zabiePrefab.gameObject, aimCoPos, Quaternion.identity);
            Sounds.僵尸吃.playWithPitch(Random.Range(0.75f, 0.9f));
        }
    }
    private void playSounds(int ID)
    {
        SoundsManager.playSounds(ID);
    }
}
