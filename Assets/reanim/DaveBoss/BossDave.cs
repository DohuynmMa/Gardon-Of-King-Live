using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

/// <summary>
/// 这是boss一形态
/// </summary>
public class BossDave : MonoBehaviour
{
    public List<GameObject> shootPos;
    public List<GameObject> backPos;
    public List<BossDaveAWM> awms;
    public DaveBossState daveBossState = DaveBossState.idle;
    public GameObject mofazhen;
    public Bullet bomb;//手雷prefab

    public BossDave2 act2Prefab;//二阶段prefab

    private float changeTimer;//切换形态timer

    Animator anim;
    Entity entity;
    public enum DaveBossState
    {
        idle,
        shoot,
        rage,
        bomb,
    }
    private void Awake()
    {
        anim = GetComponent<Animator>();
        entity = GetComponent<Entity>();
        entity.entityGroup = EntityGroup.enemy;
        entity.entityState = EntityState.enable;
    }
    private void Start()
    {
        DOVirtual.DelayedCall(2f, () =>
        {
            entity.hpBar.GetComponent<Animator>().enabled = false;
        });
    }
    private void Update()
    {
        if(entity.maxHitpoint < 10000)
        {
            changeTimer += Time.deltaTime;
            if (changeTimer >= 12)
            {
                changeState();
                changeTimer = 0;
            }
            hitpointUpdate();
        }
    }
    private void hitpointUpdate()
    {
        if (entity.hitpoint <= 1000)
        {
            transitionToACT2();
            entity.maxHitpoint = 999999999;
            entity.hitpoint = entity.maxHitpoint;
        }
    }
    private void changeState()
    {
        transitionToIdle();
        DOVirtual.DelayedCall(2f / DataManager.Instance.data.gameSpeed, () =>
        {
            switch (Random.Range(0,4))
            {
                case 0:
                    transitionToIdle();
                    break;
                case 1:
                    transitionToShoot();
                    break;
                case 2:
                    transitionToRage();
                    break;
                case 3:
                    transitionToThrowBomb();
                    break;
            }
        });
    }

    /// <summary>
    /// 定期给全部敌人上狂暴buff
    /// </summary>
    private void rage()
    {
        SoundsManager.playSounds(47, 0.3f);
        GameObject[] objs = GameObject.FindGameObjectsWithTag("Entity");
        foreach(GameObject obj in objs)
        {
            if(obj.GetComponent<Entity>() != null)
            {
                Entity entity = obj.GetComponent<Entity>();

                if (entity.hasParent || entity.hitpoint <= 0 || entity.entityState != EntityState.enable) continue;

                if (entity.entityGroup != this.entity.entityGroup) continue;

                BuffManager.Instance.addBuff(entity, 5f, BuffType.Rage);
            }
        }
    }//anim
    private void transitionToIdle()
    {
        foreach (BossDaveAWM awm in awms)
        {
            awm.transform.DOPath(new Vector3[] { backPos[awm.id].transform.position }, 0.5f, PathType.CatmullRom).SetEase(Ease.OutQuad).OnComplete(()=> {
                if (awm.id == 2) {
                    daveBossState = DaveBossState.idle;
                }
            });
        }
        anim.SetBool("丢手雷", false);
        anim.SetBool("rage", false);
        anim.SetBool("shoot", false);
        mofazhen.GetComponent<SpriteRenderer>().color = Color.white;
    }
    private void transitionToShoot()
    {
        daveBossState = DaveBossState.shoot;
        foreach(BossDaveAWM awm in awms)
        {
            awm.transform.DOPath(new Vector3[] { shootPos[awm.id].transform.position }, 0.5f, PathType.CatmullRom).SetEase(Ease.OutQuad);
        }
        anim.SetBool("shoot",true);
        mofazhen.GetComponent<SpriteRenderer>().color = Color.green;
    }
    private void transitionToRage()
    {
        daveBossState = DaveBossState.rage;
        anim.SetBool("rage", true);
        mofazhen.GetComponent<SpriteRenderer>().color = new Color32(233,0,255,255);
    }
    private void transitionToThrowBomb()
    {
        daveBossState = DaveBossState.bomb;
        DOVirtual.DelayedCall(2.5f, () =>
        {
            entity.aim = null;
        });
        anim.SetBool("丢手雷", true);
        mofazhen.GetComponent<SpriteRenderer>().color = Color.red;
    }
    private void transitionToACT2()
    {
        AI_Manager.Instance.enabled = false;
        bool playVideo = !DataManager.Instance.data.skipVideo;
        if(playVideo) VideoManager.Instance.play(1);
        GameManager.Instance.specCellSet = true;
        HandManager.Instance.stopAddEntity();
        GameObject[] objs = GameObject.FindGameObjectsWithTag("Entity");
        foreach (GameObject obj in objs)
        {
            if (obj.GetComponent<Entity>() == null) continue;
            Entity entity = obj.GetComponent<Entity>();
            if (entity.hasParent || entity.GetComponent<BossDave2>() != null) continue;
            entity.entityDie();
        }
        Destroy(GameManager.Instance.tower3);
        Destroy(GameManager.Instance.tower4);
        Destroy(GameManager.Instance.home2);
        GameManager.Instance.tower3 = null;
        GameManager.Instance.tower4 = null;
        GameManager.Instance.home2 = null;
        DOVirtual.DelayedCall(playVideo ? VideoManager.Instance.getTime(1) : 0.5f, () =>
        {
            Instantiate(act2Prefab);
            Destroy(gameObject);
        });
    }

    private void playSound(int ID)//动画
    {
        SoundsManager.playSounds(ID);
    }
    private void 落地()//anim
    {
        CameraManager.Instance.shake(0.5f);
        Sounds.砸瘪.playWithPitch();
    }
}
