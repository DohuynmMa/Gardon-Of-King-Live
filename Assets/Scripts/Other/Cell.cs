using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.Utils;
public enum CellState
{
    enable,
    disable
}
public class Cell : MonoBehaviour
{
    public int ID;
    public CellState cellState;
    public int cellArea;
    public Entity currentEntity;
    public bool towerCell = false;
    /// <summary>
    /// 判定是否可以放置
    /// </summary>
    public void OnUp()
    {
        if (cellState == CellState.disable && HandManager.Instance.currentEntity.GetComponent<MinerZombie>() == null) return;
        if (HandManager.Instance.currentEntity.GetComponent<MinerZombie>() != null && GameManager.Instance.specCellSet) return;
        if (cellArea == 4) return;
        HandManager.Instance.onCellMouseUp(this);
    }
    
    private void Start()
    {
        if (cellArea == 3) cellState = CellState.disable;
    }

    public bool addEntityByLive(EntityType type, EntityGroup entityGroup,string entityName) // 收到网络包，放置实体
    {
        Entity entityPrefeb = HandManager.Instance.getEntityPrefeb(type);
        if (entityPrefeb == null)
        {
            throw new System.Exception("null entityprefeb");
        }
        //确定位置
        Vector3 pos = entityPosition(entityPrefeb);

        //实例化并且初始化实体
        var entity = Instantiate(entityPrefeb, pos, Quaternion.identity);
        entity.entityGroup = entityGroup;
        entity.lifeTimer = 0;
        entity.entityName = entityName;
        entity.hitpoint = entity.maxHitpoint;
        //判断是不是可以全屏放置的卡牌 Miner 等
        if (entity.GetComponent<MinerZombie>() != null)
        {
            entity.transform.position = (entity.entityGroup == EntityGroup.friend ? GameManager.Instance.home1 : GameManager.Instance.home2).transform.position;
            entity.GetComponent<MinerZombie>().dest = Utils.getEntityBoxColliderPos(entity);
        }
        //防具实体和护盾实体的处理
        if (entity.GetComponent<ArmorEntity>() != null)
        {
            if (entity.GetComponent<ArmorEntity>().hasArmor) entity.GetComponent<ArmorEntity>().armorHp = entity.GetComponent<ArmorEntity>().maxArmorHp;
        }
        if (entity.GetComponent<ShieldEntity>() != null)
        {
            if (entity.GetComponent<ShieldEntity>().hasShield) entity.GetComponent<ShieldEntity>().shieldHitpoint = entity.GetComponent<ShieldEntity>().shieldMaxHitpoint;
        }

        //根据阵营翻转
        if (entity.entityGroup == EntityGroup.enemy)
        {
            entity.transform.localScale = new Vector3(
                entity.transform.localScale.x * -1,
                entity.transform.localScale.y,
                entity.transform.localScale.z
            );
        }

        //这里会特殊处理一些人因犯低级错误导致的位置和大小偏移
        if (entity.GetComponent<SunFlower>() != null)
        {
            entity.transform.localScale = new Vector3(1, 1, 1);
        }

        //根据移动速度是否为0锁定位置
        if (entity.moveSpeed == 0)
        {
            entity.lockPos = entity.transform.position;
        }

        Sounds.种植物.playWithPitch(UnityEngine.Random.Range(0.9f, 1.1f));
        entity.updateHpBarImage();
        entity.transitionToEnable();
        if (entity.entityNameUI != null) entity.entityNameUI.text = entity.entityName;
        return true;
    }
    public bool addEntityByHand(Entity entity, EntityGroup entityGroup) // 玩家通过 HandManager 放置实体
    {
        if (currentEntity != null)
        {
            if (HandManager.Instance.currentEntity.moveSpeed == 0)
            {
                print("has Entity");
                return false;
            }
        }
        addEntity(currentEntity = entity, entityGroup);
        if (currentEntity.moveSpeed != 0) currentEntity = null;
        return true;
    }
    public bool addEntityDirectly(Entity entity, EntityGroup entityGroup) // AI 直接放置实体
    {
        if (currentEntity != null)
        {
            return false;
        }
        if (entity == null) return false;
        addEntity(entity, entityGroup);
        return true;
    }
    
    /// <summary>
    /// 实体的添加和初始化
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="entityGroup"></param>
    private void addEntity(Entity entity, EntityGroup entityGroup)
    {
        if (!GameManager.Instance.zombiesComingSoundFlag && entity.entityType.isZombie())
        {
            GameManager.Instance.zombiesComingSoundFlag = true;
            Sounds.ZombiesAreComing.play();
        }
        entity.lifeTimer = 0;
        if (entity.golden)
        {
            SpriteRenderer[] spriteRenderers = entity.GetComponentsInChildren<SpriteRenderer>(true);
            if (spriteRenderers == null) return;
            
            if (entity.GetComponent<ArmorEntity>()!= null)
            {
                entity.GetComponent<ArmorEntity>().maxArmorHp *= 10;
                entity.GetComponent<ArmorEntity>().armorHp = entity.GetComponent<ArmorEntity>().maxArmorHp;
            }
            if (entity.GetComponent<ShieldEntity>() != null)
            {
                entity.GetComponent<ShieldEntity>().shieldMaxHitpoint *= 10;
                entity.GetComponent<ShieldEntity>().shieldHitpoint = entity.GetComponent<ShieldEntity>().shieldMaxHitpoint;
            }
            entity.damage *= 2;
            entity.maxHitpoint *= 10;
        }

        entity.hitpoint = entity.maxHitpoint;
        if (entity.GetComponent<ArmorEntity>() != null)
        {
            if (entity.GetComponent<ArmorEntity>().hasArmor) entity.GetComponent<ArmorEntity>().armorHp = entity.GetComponent<ArmorEntity>().maxArmorHp;
        }
        if (entity.GetComponent<ShieldEntity>() != null)
        {
            if (entity.GetComponent<ShieldEntity>().hasShield) entity.GetComponent<ShieldEntity>().shieldHitpoint = entity.GetComponent<ShieldEntity>().shieldMaxHitpoint;
        }


        entity.modeSet();//根据模式设置属性,满足模式的需要
        if (entityGroup == EntityGroup.enemy)
        {
            entity.transform.localScale = new Vector3(
                entity.transform.localScale.x * -1,
                entity.transform.localScale.y,
                entity.transform.localScale.z
            );
        }
        //这里会特殊处理一些人因犯低级错误导致的位置和大小偏移
        if (entity.GetComponent<SunFlower>() != null)
        {
            entity.transform.localScale = new Vector3(1, 1, 1);
        }

        Sounds.种植物.playWithPitch(Random.Range(0.9f, 1.1f));
        entity.entityGroup = entityGroup;
        entity.cell = this;
        entity.updateHpBarImage();
        Vector3 colliderPos3 = entityPosition(entity);
        if (entity.GetComponent<MinerZombie>() != null)//判断是不是可以全屏放置的卡牌 Miner 等
        {
            entity.transform.position = (entity.entityGroup == EntityGroup.friend ? GameManager.Instance.home1 : GameManager.Instance.home2).transform.position;
            entity.GetComponent<MinerZombie>().dest = colliderPos3;
        }
        else
        {
            entity.transform.position = colliderPos3;
        }
        entity.transitionToEnable();
        if (entity.moveSpeed == 0)
        {
            entity.lockPos = colliderPos3;
        }
    }

    public Vector3 entityPosition(Entity entity)
    {
        Vector2 colliderPos2 = GetComponent<BoxCollider2D>().bounds.center;
        Vector3 colliderPos3 = new Vector3(
     colliderPos2.x + entity.offsetX * (entity.GetComponent<Zombie>() == null ? 1 : 1.5f),
     colliderPos2.y + entity.offsetY * (entity.GetComponent<Zombie>() == null ? 1 : 0.5f),
     0);
        return colliderPos3;
    }

}
