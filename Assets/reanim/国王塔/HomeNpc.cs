using UnityEngine;
using Assets.Scripts.Utils;
public enum HomeNpcType
{
    none,
    Dave
}
public class HomeNpc : MonoBehaviour
{
    public HomeNpcType homeNpcType = HomeNpcType.none;
    public Home home;//房门

    public Entity currentAim;//当前目标

    public GameObject target;//准心

    public GameObject bloodEffect;//溅血粒子

    public float shootDuration;
    private float shootTimer;

    private float syncAimTimer = 0.4f;//多人游戏同步目标

    public void npcUpdate()
    {
        switch (homeNpcType)
        {
            case HomeNpcType.none:
                return;
            case HomeNpcType.Dave:
                daveUpdate();
                break;
        }
    }
    private void daveUpdate()
    {
        shootTimer += Time.deltaTime;
        aimingToAimToShoot();
    }
    public void aimingToAimToShoot()
    {
        if (currentAim == null)
        {
            currentAim = findingAim();
            target.GetComponent<Home_Target>().hide();
            return;
        }
        if (currentAim.hitpoint > 0)
        {
            target.GetComponent<Home_Target>().appear();
            target.GetComponent<Home_Target>().moveTo(currentAim);
        }
        if (shootTimer >= shootDuration)
        {
            if (target.GetComponent<Home_Target>().isAimed)
            {
                shootTimer = 0;
                GetComponent<Animator>().SetTrigger("attack");
            }
        }
    }
    private Entity findingAim()
    {
        float shootRange = home.GetComponent<Entity>().range;
        float closestDistance = 999;
        GameObject closestAim = null;

        GameObject[] allEntities = GameObject.FindGameObjectsWithTag("Entity");

        foreach (GameObject entityObject in allEntities)
        {
            if (entityObject == null || !entityObject.activeSelf)
                continue;

            Entity entity = entityObject.GetComponent<Entity>();

            if (entity == null || entity.hitpoint <= 0)
                continue;

            if (entityObject == gameObject || entity.entityState == EntityState.disable || entity.entityGroup == home.GetComponent<Entity>().entityGroup)
                continue;

            if (entity.tag == "Home" || entity.hasParent)
                continue;

            if (entity.GetComponent<MinerZombie>() != null)
            {
                if (entity.GetComponent<MinerZombie>().inMining) continue;
            }

            float distance = Vector3.Distance(entity.getEntityBoxColliderPos(), home.transform.position);

            //坚果会成为优先攻击目标
            if (entity.entityType == EntityType.WallNut && distance <= shootRange) return entity;

            if (distance > shootRange)
                continue;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestAim = entityObject;
            }
        }

        if (closestAim != null)
            return closestAim.GetComponent<Entity>();
        else return null;
    }
    private void shoot()
    {
        if(currentAim == null)
        {
            return;
        }
        CameraManager.Instance.shake(-0.2f);
        Vector2 colliderPos2 = currentAim.GetComponent<BoxCollider2D>().bounds.center;
        Vector3 aimPos = new Vector3(colliderPos2.x, colliderPos2.y, 0);
        for (int i = 0; i < 30; i++)
        {
            if (bloodEffect == null) return;
            GameObject breakEff = GameObject.Instantiate(bloodEffect, aimPos, Quaternion.identity);
            breakEff.GetComponent<Animator>().speed *= 0.5f;
        }
        currentAim.changeHitpoint(10);
        currentAim = null;
        target.GetComponent<Home_Target>().isAimed = false;
    }
    private void playSound(int ID)//动画
    {
        SoundsManager.playSounds(ID);
    }
    private void playVoice(int ID)//动画
    {
        SoundsManager.playVoice(ID);
    }
}
