using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.Animation;

public class BucketZombie : ArmorEntity
{
    private Entity entity;//僵尸套着的实体组件
    private bool hasArm;
    private bool hasHead;

    public GameObject armPrefeb;//掉手特效
    public GameObject headPrefeb;//掉头特效
    public GameObject armorPrefeb;//掉防具特效

    public GameObject armor;//防具


    public List<Sprite> armorSprites;//防具状态图

    private float shoutTime;//吼叫间隔
    private float shoutTimer;
    public bool isShout;

    private void Awake()
    {
        entity = GetComponent<Entity>();
        hasArm = true;
        hasHead = true;
        hasArmor = true;
    }
    private void Start()
    {
        shoutTime = Random.Range(6f, 12f);
    }

    private void Update()
    {
        if (hasArmor)
        {
            if (armorHp <= 0)
            {
                fallArmor();
                entity.hpBarInner.fillAmount = 1;
            }
            else if (armorHp <= maxArmorHp * 0.3f)
            {
                armor.GetComponent<SpriteRenderer>().sprite = armorSprites[2];
            }
            else if (armorHp <= maxArmorHp * 0.6f)
            {
                armor.GetComponent<SpriteRenderer>().sprite = armorSprites[1];
            }
            else armor.GetComponent<SpriteRenderer>().sprite = armorSprites[0];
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

    private void shout()//随机乱叫
    {
        AudioHelper.normalZombieShout();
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
        transform.GetChild(0).Find("Zombie_outerarm_hand").gameObject.SetActive(false);
        transform.GetChild(0).Find("Zombie_outerarm_lower").gameObject.SetActive(false);
        transform.GetChild(0).Find("Zombie_outerarm_upper").GetComponent<SpriteResolver>()
            .SetCategoryAndLabel("arm", "incomplete");
        hasArm = false;
        Sounds.僵尸丢手.play();
        Vector3 currentPos = transform.position;//调节的位置
        currentPos.x -= 0.1f;
        GameObject fallArm = GameObject.Instantiate(armPrefeb, currentPos, Quaternion.identity);
    }
    private void hideHead()
    {
        transform.GetChild(0).Find("Zombie_head").gameObject.SetActive(false);
        transform.GetChild(0).Find("Zombie_jaw").gameObject.SetActive(false);
        hasHead = false;
        Sounds.僵尸丢手.play();
        Vector3 currentPos = transform.position;//调节的位置
        currentPos.y += 0.6f;
        GameObject fallHead = GameObject.Instantiate(headPrefeb, currentPos, Quaternion.identity);
    }
    private void fallArmor()
    {
        armor.gameObject.SetActive(false);
        hasArmor = false;
        Vector3 currentPos = transform.position;//调节的位置
        currentPos.y += 0.5f;
        GameObject fallArmor = GameObject.Instantiate(armorPrefeb, currentPos, Quaternion.identity);
    }
}
