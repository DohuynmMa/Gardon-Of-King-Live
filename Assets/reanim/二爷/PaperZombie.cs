using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Assets.Scripts.Utils;
public class PaperZombie : ShieldEntity
{
    Entity entity;

    public GameObject paper;

    public List<Sprite> paperSprites;
    public List<Sprite> headSprites;//0:正常 1:红温

    public Image shieldBar;
    public Image shieldBarInner;
    public GameObject shieldBarIcon;
    public bool hasArm = true;
    public bool hasHead = true;
    public bool hasAngry = false;

    public GameObject armPrefab;
    public GameObject headPrefab;
    public GameObject paperPrefab;

    private float healTimer;
    private void Awake()
    {
        entity = GetComponent<Entity>();
    }
    private void Start()
    {
        DOVirtual.DelayedCall(0.1f, () =>
        {
            shieldBarIcon.GetComponent<Image>().sprite = ImageManager.Instance.hpBarIcon[entity.entityGroup == EntityGroup.friend ? 6 : entity.golden ? 9 : 7];
            shieldBarInner.GetComponent<Image>().sprite = ImageManager.Instance.hpBarImages[entity.entityGroup == EntityGroup.friend ? 10 : 11];
        });
    }
    private void Update()
    {
        healTimer += Time.deltaTime;
        if (healTimer >= 3)
        {
            entity.agent.enabled = false;
            entity.agent.enabled = true;
            healTimer = 0;
        }
        if (hasShield)
        {
            if (shieldHitpoint <= 0 || entity.hitpoint <= 0)
            {
                fallPaper();
                paper.GetComponent<SpriteRenderer>().sprite = null;
                return;
            }
            else if(shieldHitpoint <= 3)
            {
                paper.GetComponent<SpriteRenderer>().sprite = paperSprites[2];
            }
            else if (shieldHitpoint <= 6)
            {
                paper.GetComponent<SpriteRenderer>().sprite = paperSprites[1];
            }
            else
            {
                paper.GetComponent<SpriteRenderer>().sprite = paperSprites[0];
            }
            shieldBarUpdate();
        }
        if (entity.hitpoint <= 5 && hasArm)
        {
            fallArm();
        }
        if (entity.hitpoint <= 0 && hasHead)
        {
            hideHead();
        }
    }
    private void fallArm()
    {
        transform.GetChild(0).Find("Zombie_paper_leftarm_lower").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_paper_hands3").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_paper_hands").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_paper_leftarm_upper2").gameObject.SetActive(true);
        hasArm = false;
        Sounds.僵尸丢手.play();
        Vector3 currentPos = transform.position;//调节的位置
        currentPos.x -= 1.7f;
        GameObject fallArm = GameObject.Instantiate(armPrefab, currentPos, Quaternion.identity);
    }
    private void hideHead()
    {
        Sounds.僵尸丢手.play();
        transform.GetChild(0).Find("Zombie_paper_glasses").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_jaw").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_paper_hairpiece").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_pupils").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_paper_head_look").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_paper_madhead").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_head").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_hair").GetComponent<SpriteRenderer>().sprite = null;
        hasHead = false;
        Vector3 currentPos = transform.position;//调节的位置
        currentPos.y += 0.6f;
        GameObject fallHead = GameObject.Instantiate(headPrefab, currentPos, Quaternion.identity);
        fallHead.GetComponent<SpriteRenderer>().sprite = headSprites[!hasAngry ? 0 : 1];
    }
    private void fallPaper()//发怒
    {
        Sounds.报纸掉落.playWithPitch();
        hasShield = false;
        shieldBar.gameObject.SetActive(false);
        GetComponent<Animator>().SetTrigger("ThrowPaper");
        entity.moveSpeed *= 0.001f;
        entity.agent.speed = entity.moveSpeed;
        Vector3 currentPos = transform.position;//调节的位置
        currentPos.x += 0.6f; currentPos.y += 0.56f;
        GameObject fallPaper = GameObject.Instantiate(paperPrefab, currentPos, Quaternion.identity);
    }
    private void transitionToAngry()
    {
        if (hasAngry) return;
        AudioHelper.paperZombieAngry();
        entity.moveSpeed *= 5000f;
        entity.agent.speed = entity.moveSpeed;
        entity.hitTime *= 0.3f;
        hasAngry = true;
    }
    private void shieldBarUpdate()
    {
        shieldBar.gameObject.SetActive(entity.entityState == EntityState.enable);
        shieldBarInner.fillAmount = shieldHitpoint / shieldMaxHitpoint;

        Vector3 offsetPos = transform.position;
        offsetPos.y += entity.hpBaroffsetY + 0.2f; offsetPos.x += entity.hpBaroffsetX + 0.3f;
        Utils.uiMove(shieldBar.gameObject, offsetPos);
    }
    private void animSetMoveSpeed(float speed)
    {
        entity.moveSpeed = speed;
        entity.agent.speed = entity.moveSpeed;
    }
    private void playSound(int ID)//ANIMATION
    {
        SoundsManager.playSounds(ID);
    }
}
