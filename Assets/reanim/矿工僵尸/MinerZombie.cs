using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using DG.Tweening;
using Assets.Scripts.Utils;
public class MinerZombie : MonoBehaviour
{
    Entity entity;
    [SerializeField]private bool hasArm;
    [SerializeField]private bool hasHead;
    public bool hasArmor;
    public bool inMining = true;//是否挖土

    public GameObject armPrefeb;//掉手特效
    public GameObject headPrefeb;//掉头特效
    public GameObject armorPrefeb;//掉防具特效
    public GameObject armor;//防具

    public Sprite 矿工断臂;


    public List<Sprite> armorSprites;//防具状态图

    public Vector3 dest;
    private void Awake()
    {
        entity = GetComponent<Entity>();
        hasArm = true;
        hasHead = true;
        hasArmor = true;
    }
    private void Update()
    {
        if (inMining)
        {
            GetComponent<NavMeshAgent>().enabled = true;
        }
        if (hasArmor)
        {
            if (entity.hitpoint <= 10)
            {
                fallArmor();
            }
            else if (entity.hitpoint <= 13)
            {
                armor.GetComponent<SpriteRenderer>().sprite = armorSprites[2];
            }
            else if (entity.hitpoint <= 15)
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
    }
    public void mine()
    {
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        agent.enabled = true;
        if (GetComponent<NavMeshAgent>() != null && GetComponent<NavMeshAgent>().enabled && inMining)
        {
            agent.speed = 3f;
            if (!agent.isOnNavMesh)
            {
                agent.enabled = false;
            }
            agent.SetDestination(dest);
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance && agent.velocity.sqrMagnitude == 0f)
            {
                entity.GetComponent<NavMeshAgent>().speed = 0;
                entity.anim.SetTrigger("出土");
                if(entity.entityType == EntityType.MinerZombie2)
                {
                    entity.range = 4f;
                    agent.stoppingDistance = entity.range;
                }
                DOVirtual.DelayedCall((entity.entityType == EntityType.MinerZombie2 ? 3f : 5f) / DataManager.Instance.data.gameSpeed, () =>
                {
                    inMining = false;
                    entity.transitionToEnable();
                    for (int i = 0; i < entity.spriteRenderers.Length; i++)
                    {
                        if (entity.spriteRenderers[i].gameObject.tag == "Shadow") continue;
                        entity.spriteRenderers[i].sortingLayerName = "Entity";
                    }
                    entity.GetComponent<NavMeshAgent>().speed = entity.moveSpeed;
                });
            }
        }
    }
    private void fallArm()
    {
        if(entity.entityType == EntityType.MinerZombie2)
        {
            transform.GetChild(0).Find("左上臂").GetComponent<SpriteRenderer>().sprite = entity.entityGroup == EntityGroup.enemy ? entity.redSkin[2] : entity.blueSkin[2];
        }
        transform.GetChild(0).Find("Zombie_digger_outerarm_hand").GetComponent<SpriteRenderer>().sprite = null;
        transform.GetChild(0).Find("Zombie_digger_outerarm_lower").GetComponent<SpriteRenderer>().sprite = null;
        hasArm = false;
        Sounds.僵尸丢手.play();
        Vector2 colliderPos2 = entity.boxCollider.bounds.center;
        Vector3 currentPos = new Vector3(colliderPos2.x, colliderPos2.y, entity.transform.position.z);
        currentPos.x -= entity.entityType == EntityType.MinerZombie2 ? 2.2f : 1.7f;
        GameObject fallArm = GameObject.Instantiate(armPrefeb, currentPos, Quaternion.identity);
        fallArm.GetComponent<LostArm>().ownEntity = entity;
    }
    private void playSound(int ID)//ANIMATION
    {
        SoundsManager.playSounds(ID);
    }
    private void hideHead()
    {
        DOVirtual.DelayedCall(0.2f / DataManager.Instance.data.gameSpeed, () =>
        {
            Vector3 currentPos = transform.position;//调节的位置
            currentPos.y += 0.6f;
            GameObject fallHead = GameObject.Instantiate(headPrefeb, currentPos, Quaternion.identity);
        });
        transform.GetChild(0).Find("Zombie_digger_head").GetComponent<SpriteRenderer>().sprite = null;
        Sounds.僵尸丢手.play();
        hasHead = false;
    }
    private void fallArmor()
    {
        armor.gameObject.SetActive(false);
        if (entity.entityType == EntityType.MinerZombie2)
        {
            transform.GetChild(0).Find("图层 2").GetComponent<SpriteRenderer>().sprite = null;
        }
        else
        {
            transform.GetChild(0).Find("Zombie_digger_hardhat").GetComponent<SpriteRenderer>().sprite = null;
        }
        hasArmor = false;
        Vector3 currentPos = transform.position;//调节的位置
        currentPos.y += 0.5f;
        GameObject fallArmor = GameObject.Instantiate(armorPrefeb, currentPos, Quaternion.identity);
    }
    private void mineGem()//anim : 发射随机宝石
    {
        if (entity.aim == null) return;
        int temp = Random.Range(5, 30);
        if (temp >= 20) temp = Random.Range(10, 30);
        temp *= 2;
        if(Utils.scene == "Game_MultiPlayer")
        {
            for (int i = 0; i < 20; i++)
            {
                entity.shoot();
            }
        }
        else
        {
            for (int i = 0; i < temp; i++)
            {
                entity.shoot();
            }
            for (int i = 0; i < entity.randomAims.Count; i++)
            {
                if (entity.randomAims[i] == null) entity.randomAims.Remove(entity.randomAims[i]);
            }
            entity.aim = entity.findingClosestAim();
        }
    }
}
