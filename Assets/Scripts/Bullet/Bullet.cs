using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Assets.Scripts.Utils;
public class Bullet : MonoBehaviour
{
    public BulletType bulletType;
    public GameObject breakEffectParent;
    public Sprite breakEffect;
    public float speed;
    public float damage;
    public bool ifDestory;
    public Vector3 direction;
    public Entity shooter;
    public float flyRange;
    public Sounds hitSounds = Sounds.子弹打中普通; //击中音效
    public List<Entity> damagedEntity;
    /// <summary>
    /// 1:直线 2:抛物线
    /// </summary>
    public int flyMode;
    public BuffType hitBuffType;
    public float hitBuffTime;
    public float destroyTime = 0;//等待时间后删除 不要再inspector里面改!
    public bool allAim = false;//是否碰到任意敌方目标就造成伤害?

    private float flyEffectTimer;
    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.tag == "Entity" || other.tag == "Home")
        {
            if (destroyTime != 0) return;
            Entity entity = other.GetComponent<Entity>();
            if (entity == null) return;
            if (entity == shooter || ((!allAim || Utils.scene == "Game_MultiPlayer") && entity != shooter.aim) || shooter.entityGroup == entity.entityGroup || hasDamaged(entity)) return;
            if (!damagedEntity.Contains(entity)) damagedEntity.Add(entity);
            if (hitBuffType != BuffType.none)
            {
                if(entity.GetComponent<PaperZombie>() != null)//判断是否有Shield
                {
                    PaperZombie zombie = entity.GetComponent<PaperZombie>();
                    if (zombie.hasShield)
                    {
                        if(flyMode != 1) BuffManager.Instance.addBuff(entity, hitBuffTime, hitBuffType);
                    }
                    else BuffManager.Instance.addBuff(entity, hitBuffTime, hitBuffType);
                }
                else
                {
                    BuffManager.Instance.addBuff(entity, hitBuffTime, hitBuffType);
                }
            }
            if(destroyTime == 0) entity.changeHitpoint(damage,this,shooter);
            if (other.GetComponent<ConeZombie>() != null)
            {
                if (other.GetComponent<ConeZombie>().hasArmor)
                {
                    new[]
                    {
                        Sounds.子弹打中塑料1, Sounds.子弹打中塑料2,
                    }
                    .random().playWithPitch();
                }
            }
            else if (other.GetComponent<BucketZombie>() != null)
            {
                if (other.GetComponent<BucketZombie>().hasArmor)
                {
                    new[]
                    {
                        Sounds.子弹打铁1, Sounds.子弹打铁2,
                    }
                    .random().playWithPitch();
                }
            }
            else if (hitSounds == Sounds.子弹打中普通) hitSounds.playWithPitch();

            if (hitSounds != Sounds.子弹打中普通 && hitSounds != Sounds.水晶破碎 && hitSounds != Sounds.水晶破碎2) hitSounds.playWithPitch();
            if(hitSounds == Sounds.水晶破碎 || hitSounds == Sounds.水晶破碎2)
            {
                new[]
                    {
                        Sounds.水晶破碎, Sounds.水晶破碎2,
                    }
                    .random().playWithPitch(Random.Range(1.2f, 1.6f), Random.Range(0.35f, 0.45f));
            }

            if (ifDestory && destroyTime == 0)
            {
                breakEvent();
                breakBullet();
            }
        }
    }
    public void breakBullet()
    {
        if (bulletType == BulletType.NPea)//判断是不是糯米汁豌豆
        {
            GameObject nuomizhi =  GameObject.Instantiate(GetComponent<NPea>().nuomizhi, transform.position, Quaternion.identity);
            nuomizhi.GetComponent<nuomizhiEffect>().parentEntityGroup = shooter.entityGroup;
        }
        for (int i = 0; i < 12 / (bulletType == BulletType.Gem ? 6 : 1); i++)
        {
            if (breakEffectParent == null || breakEffect == null) continue;
            GameObject breakEff = GameObject.Instantiate(breakEffectParent, transform.position, Quaternion.identity);
            breakEff.GetComponent<SpriteRenderer>().sprite = breakEffect;
            if (bulletType == BulletType.Gem)
            {
                breakEff.GetComponent<SpriteRenderer>().color = GetComponent<SpriteRenderer>().color;
            }
        }
        DOVirtual.DelayedCall(destroyTime / DataManager.Instance.data.gameSpeed, () =>
        {
            Destroy(gameObject);
        });
    }
    public virtual void breakEvent()//子弹破坏的事件
    {
    }
    private bool hasDamaged(Entity entity)
    {
        foreach (Entity e in damagedEntity)
        {
            if (entity == e) return true;
        }
        return false;
    }
}
