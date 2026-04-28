using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class nuomizhiEffect : MonoBehaviour
{
    public EntityGroup parentEntityGroup;
    private void Start()
    {
        DOVirtual.DelayedCall(3f, () =>
        {
            Destroy(gameObject);
        });
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.tag == "Entity")
        {
            if (other.GetComponent<Entity>() == null) return;
            Entity entity = other.GetComponent<Entity>();
            if (entity.entityState != EntityState.enable) return;
            if(entity.entityGroup == parentEntityGroup)
            {
                if (BuffManager.Instance.hasBuff(entity, BuffType.NurlMe)) return;
                BuffManager.Instance.addBuff(entity, 5, BuffType.NurlMe);
            }
        }
    }
}
