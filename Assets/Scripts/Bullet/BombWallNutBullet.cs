using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.Utils;
using System;

public class BombWallNutBullet : Bullet
{
    Entity aim;
    Vector3 shooterCoPos;
    Vector3 aimCoPos;
    CircleCollider2D boxCollider;
    public BombEffect bombPrefab;
    private void Awake()
    {
        boxCollider = GetComponent<CircleCollider2D>();
    }
    private void Start()
    {
        aim = shooter.aim;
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
        if (aim == null)
        {
            breakBullet();
            return;
        }
        if (aim.hitpoint <= 0)
        {
            breakBullet();
            return;
        }
        Vector2 colliderPos1 = boxCollider.bounds.center;
        shooterCoPos = new Vector3(colliderPos1.x, colliderPos1.y, 0);

        Vector2 colliderPos2 = aim.GetComponent<BoxCollider2D>().bounds.center;
        aimCoPos = new Vector3(colliderPos2.x, colliderPos2.y, 0);
        if (shooter == null)
        {
            breakBullet();
            return;
        }

        if (shooter.boxCollider.dist(boxCollider) > flyRange)
        {
            breakBullet();
        }

        Vector3 directionTemp = aimCoPos - shooterCoPos;
        transform.position += (directionTemp.x >= 0 ? Vector3.right : Vector3.left) * Math.Abs(directionTemp.x) * 2.2f * Time.deltaTime;
    }
    public override void breakEvent()
    {
        BombEffect bombEffect = Instantiate(bombPrefab, transform.position, Quaternion.identity);
        bombEffect.entity = shooter;
    }
}
