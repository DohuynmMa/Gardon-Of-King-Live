using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Assets.Scripts.Utils;

public class Son : Bullet
{
    Entity aim;
    public Entity impPrefeb;
    Vector3 shooterCoPos;
    Vector3 aimCoPos;
    CircleCollider2D boxCollider;
    public List<GameObject> changeSkinParts;
    public List<Sprite> groupSkinsRed;
    public List<Sprite> groupSkinsBlue;
    private void Awake()
    {
        boxCollider = GetComponent<CircleCollider2D>();
    }
    private void Start()
    {
        aim = shooter.aim;
        transform.localScale = new Vector3(shooter.transform.localScale.x >= 0 ? 1.4f : -1.4f, 1.4f, 1.4f);
        int i = 0;
        foreach(GameObject obj in changeSkinParts)
        {
            if(shooter.entityGroup == EntityGroup.enemy){
                obj.GetComponent<SpriteRenderer>().sprite = groupSkinsRed[i];
            }
            else obj.GetComponent<SpriteRenderer>().sprite = groupSkinsBlue[i];
            i++;
        }
        Vector2 colliderPos1 = boxCollider.bounds.center;
        shooterCoPos = new Vector3(colliderPos1.x, colliderPos1.y, 0);

        Vector2 colliderPos2 = aim.GetComponent<BoxCollider2D>().bounds.center;
        aimCoPos = new Vector3(colliderPos2.x, colliderPos2.y, 0);
        GetComponent<Rigidbody2D>().AddForce(Vector2.up * (5 + (aimCoPos.y - shooterCoPos.y)), ForceMode2D.Impulse);
    }
    private void Update()
    {
        bulletFly();
    }
    private void bulletFly()
    {
        if (shooter.boxCollider == null || boxCollider == null)
        {
            summonImp();
            return;
        }
        Vector2 colliderPos1 = boxCollider.bounds.center;
        shooterCoPos = new Vector3(colliderPos1.x, colliderPos1.y, 0);

        if (aim != null)
        {
            Vector2 colliderPos2 = aim.GetComponent<BoxCollider2D>().bounds.center;
            aimCoPos = new Vector3(colliderPos2.x, colliderPos2.y, 0);
        }
        else
        {
            summonImp();
            return;
        }
        if (shooter == null)
        {
            summonImp();
            return;
        }

        if (shooter.boxCollider.dist(boxCollider) > flyRange)
        {
            summonImp();
            return;
        }

        Vector3 directionTemp = aimCoPos - shooterCoPos;
        transform.position += (directionTemp.x >= 0 ? Vector3.right : Vector3.left) * Math.Abs(directionTemp.x) * 3f * Time.deltaTime;
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.tag == "Entity")
        {
            if (other.GetComponent<Entity>().entityGroup != shooter.entityGroup && other.GetComponent<Entity>() == shooter.aim) summonImp();
        }
    }
    private void summonImp()
    {
        impPrefeb.entityGroup = shooter.entityGroup;

        if (aim == null) aimCoPos = transform.position;
        Entity imp = GameObject.Instantiate(impPrefeb, aimCoPos, Quaternion.identity);
        if (shooter.golden)
        {
            imp.golden = true;
            imp.damage *= 2;
            imp.maxHitpoint *= 10;
            imp.hitpoint = imp.maxHitpoint;
        }
        imp.transitionToEnable();
        Destroy(gameObject);
    }
}
