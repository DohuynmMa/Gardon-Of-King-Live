using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.Utils;

public class LittleWolf : MonoBehaviour
{
    Entity entity;
    public GameObject 冰冻特效;
    private void Awake()
    {
        entity = GetComponent<Entity>();
    }
    private void addIceBuffToAllEnemyWhenDie()
    {
        Sounds.冰冻音效.playWithPitch();
        Instantiate(冰冻特效,entity.transform.position,Quaternion.identity);
        foreach(Entity entity in Utils.findAllEntitiesByGroup(entity.entityGroup == EntityGroup.enemy ? EntityGroup.friend : EntityGroup.enemy))
        {
            if (entity == null) continue;
            BuffManager.Instance.addBuff(entity, 5f, BuffType.IcePlus);
        }
    }
}
