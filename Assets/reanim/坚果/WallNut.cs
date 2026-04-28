using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallNut : MonoBehaviour
{
    private Entity entity;
    public GameObject body;
    private Animator anim;
    private bool hurt1;
    private bool hurt2;
    private void Awake()
    {
        anim = GetComponent<Animator>();
        entity = GetComponent<Entity>();
        hurt1 = false;
        hurt2 = false;
    }
    private void Update()
    {
        if (entity.hitpoint <= entity.maxHitpoint * 0.3f && !hurt2)
        {
            anim.SetTrigger("hurt2");
            hurt2 = true;
        }
        else if (entity.hitpoint <= entity.maxHitpoint * 0.6f && !hurt1)
        {
            anim.SetTrigger("hurt1");
            hurt1 = true;
        }
        if (entity.entityGroup == EntityGroup.enemy)
        {
            body.transform.localScale = new Vector3(-0.18f,0.18f, 0.18f);
        }
    }
}
