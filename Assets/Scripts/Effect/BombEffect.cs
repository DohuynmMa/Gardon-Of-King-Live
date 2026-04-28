using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class BombEffect : MonoBehaviour
{
    public Entity entity;//parent entity
    public float damage;
    private void Start()
    {
        CameraManager.Instance.shake(-0.5f);
        Sounds.”£Ã“’®µØ±¨’®.playWithPitch();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Entity" || other.tag == "Home")
        {
            if (other.GetComponent<Entity>() == null) return;
            Entity entity = other.GetComponent<Entity>();
            if (entity.entityGroup == this.entity.entityGroup || entity.hitpoint <= 0 || entity.entityState != EntityState.enable) return;
            bomb(entity);
        }
    }
    private void bomb(Entity entity)
    {
        if (entity.hasParent || entity.tag == "Home")//∑¿”˘À˛…À∫¶ * 0.1
        {
            if (entity.hitpoint <= damage * 0.1f)
            {
                entity.hitpoint = 0;
                entity.entityDie();
                if (entity.hasParent) entity.parentEntity.GetComponent<Tower>().towerBreak();
            }
            else entity.changeHitpoint(damage * 0.1f);
        }
        else
        {
            if (entity.hitpoint <= damage)
            {
                BuffManager.Instance.addBuff(entity, 5f, BuffType.Bomb);
            }
            else
            {
                entity.changeHitpoint(damage);
            }
        }
    }
}
