using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 这是boss二形态
/// </summary>
public class BossDave2 : MonoBehaviour
{
    Animator anim;
    Entity entity;

    public LineRenderer line;//激光
    public GameObject 激光起点;
    public GameObject 激光终点;
    public BossDave2Target 准星;
    public DaveBossState daveBossState = DaveBossState.idle;
    public float damageTime;//激光伤害倍率
    public float damage;//激光伤害倍率

    public GameObject newBG;

    private float damageTimer;//激光伤害
    private float changeTimer;//改变形态
    public enum DaveBossState
    {
        idle,
        shoot
    }
    private void Awake()
    {
        line.positionCount = 2;
        anim = GetComponent<Animator>();
        entity = GetComponent<Entity>();
        entity.entityGroup = EntityGroup.enemy;
        entity.entityState = EntityState.enable;
        准星.entity = entity;
    }
    private void Start()
    {
        entity.hpBarInner.fillAmount = entity.hitpoint / entity.maxHitpoint;
        GameManager.Instance.BG.SetActive(false);
        Instantiate(newBG);
        Musics.戴夫BOSS二阶段.play(true);
    }
    private void Update()
    {
        hpUpdate();
        GameObject[] objs = GameObject.FindGameObjectsWithTag("Entity");
        foreach (GameObject obj in objs)
        {
            if (obj.GetComponent<Entity>() == null) continue;
            Entity entity = obj.GetComponent<Entity>();
            if (entity.hasParent || entity.GetComponent<BossDave2>() != null || entity.entityState == EntityState.disable) continue;
            if (entity.GetComponent<BoxCollider2D>().bounds.center.x > 0.1f) entity.entityDie();
        }
        if (daveBossState == DaveBossState.idle) changeTimer += Time.deltaTime;
        if (changeTimer >= 12)
        {
            transitionToShoot();
            changeTimer = 0;
        }
        damageTimer += Time.deltaTime;
        if (daveBossState == DaveBossState.shoot)
        {
            if (entity.aim == null)
            {
                激光终点.SetActive(false);
                return;
            }
            line.SetPosition(1, entity.aim.GetComponent<BoxCollider2D>().bounds.center);
            Vector3 aimPos = line.GetPosition(1);
            准星.transform.position = aimPos;
            CameraManager.Instance.shake(0.02f);
            if (准星.aimed && entity.hitpoint > 0)
            {
                激光终点.SetActive(true);
                激光终点.transform.position = entity.aim.GetComponent<BoxCollider2D>().bounds.center;
                if(damageTimer >= 0.1f)
                {
                    Entity oldAim = entity.aim;
                    entity.aim.changeHitpoint(damage * damageTime);
                    damageTimer = 0;
                    damage += 0.01f;
                }
            }
            else 激光终点.SetActive(false);
        }
    }
    private void hpUpdate()
    {
        if(entity.hitpoint <= 0)
        {
            anim.SetBool("Die", true);
            SoundsManager.stopMusic();
        }
    }
    private void bossDie()
    {
        entity.entityDie();
        GameManager.Instance.gameOver(EntityGroup.friend);
    }
    private void transitionToShoot()
    {
        if (entity.hitpoint <= 0) return;
        anim.SetTrigger("shoot");
        SoundsManager.playSounds(51, 1f, Time.timeScale);
    }
    private void daveShoot()//发射激光
    {
        daveBossState = DaveBossState.shoot;
        damage = 0.1f;
    }
    private void stopShooting()//发射激光
    {
        daveBossState = DaveBossState.idle;
        激光终点.SetActive(false);
        line.SetPosition(1, line.GetPosition(0));
        准星.transform.position = line.GetPosition(0);
        entity.aim = null;
        damage = 0.1f;
    }
    private void shake(float value)//动画
    {
        CameraManager.Instance.shake(value);
        Sounds.explosion.playWithPitch();
    }
    private void playVoice(int ID)//动画
    {
        SoundsManager.playVoice(ID);
    }
}
