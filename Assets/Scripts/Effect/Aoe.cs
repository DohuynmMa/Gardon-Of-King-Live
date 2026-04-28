using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Aoe : MonoBehaviour
{
    public Entity entity;//parent entity
    public float damage;
    public List<Entity> damagedEntity;

    public Sounds hitSound = Sounds.子弹打中普通;

    public float shake = 0;
    public bool isShake = false;

    public BuffType addBuff;
    public float addBuffTime;
    private void Start()
    {
        if(isShake) CameraManager.Instance.shake(shake);
        hitSound.playWithPitch();
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.tag == "Entity" || other.tag == "Home")
        {
            if (other.GetComponent<Entity>() == null) return;
            Entity entity = other.GetComponent<Entity>();
            if (entity.entityGroup == this.entity.entityGroup || entity.hitpoint <= 0 || entity.entityState != EntityState.enable || hasDamaged(entity)) return;
            if (entity.GetComponent<MinerZombie>() != null)
            {
                if (entity.GetComponent<MinerZombie>().inMining) return;
            }
            if (addBuff != BuffType.none) BuffManager.Instance.addBuff(entity, addBuffTime, addBuff);
            if (!damagedEntity.Contains(entity)) damagedEntity.Add(entity);
            entity.changeHitpoint(damage, this.entity.bullet,this.entity);
            hitEvent();
        }
    }
    public virtual void hitEvent()
    {

    }
    private void endAoe()
    {
        Destroy(gameObject);
    }
    private bool hasDamaged(Entity entity)
    {
        foreach(Entity e in damagedEntity)
        {
            if (entity == e) return true;
        }
        return false;
    }
}
