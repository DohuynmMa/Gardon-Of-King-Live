using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Assets.Scripts.Utils;
public class GoblinImpZombie : MonoBehaviour
{
    private Entity entity;//僵尸套着的实体组件
    private bool hasArm;
    private bool hasHead;
    public GameObject armPrefeb;//掉手特效
    public GameObject headPrefeb;//掉头特效
    private float healTimer = 2.9f;

    public GameObject beLostingHand;//会断的手臂,(要改变的贴图)

    public AudioClip lostArmSound;//掉手音效

    private void Awake()
    {
        entity = GetComponent<Entity>();
        hasArm = true;
        hasHead = true;
    }
    private void Start()
    {
        GetComponent<NavMeshAgent>().enabled = false;
        GetComponent<NavMeshAgent>().enabled = true;
    }

    private void Update()
    {
        if (entity.hitpoint <= 0 && hasArm && hasHead)
        {
            fallArmAndHead();
        }
        healTimer += Time.deltaTime;
        if (healTimer >= 3)
        {
            GetComponent<NavMeshAgent>().enabled = false;
            GetComponent<NavMeshAgent>().enabled = true;
            healTimer = 0;
        }
    }

    private void fallArmAndHead()
    {
        hasArm = false;
        hasHead = false;

        Sounds.僵尸丢手.play();
        Vector3 currentPos = transform.position;//调节的位置
        currentPos.x += 3f; currentPos.y += 1.2f;
        GameObject fallArm = GameObject.Instantiate(armPrefeb, currentPos, Quaternion.identity);
        fallArm.GetComponent<LostArm>().ownEntity = entity;
        Vector3 currentPos2 = transform.position;//调节的位置2
        GameObject fallHead = GameObject.Instantiate(headPrefeb, currentPos2, Quaternion.identity);
    }
    private void findCoin()//小鬼攻击概率爆金币
    {
        if (entity.aim == null || entity.aim.hitpoint <= 0 || entity.entityGroup == EntityGroup.enemy) return;
    }
}
