using Assets.Scripts.Utils;
using UnityEngine;

public class Pea : Bullet
{
    Entity aim;
    private void Update()
    {
        bulletFly();
    }
    private void Start()
    {
        aim = shooter.aim;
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
        transform.Translate(direction * speed * Time.deltaTime);
        if (shooter == null)
        {
            Destroy(gameObject);
            return;
        }
        var boxCollider = GetComponent<CircleCollider2D>();
        if (shooter.boxCollider.dist(boxCollider) > flyRange)
        {
            Destroy(gameObject);
        }
    }
}
