using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.AI;
using Assets.Scripts.Utils;
using UnityEngine.SceneManagement;
using TMPro;
public enum EntityState
{
    disable,
    enable
}
public enum EntityGroup
{
    friend,
    enemy,
}
public class Entity : MonoBehaviour
{
    #region 数据
    [HideInInspector] public int oldInstanceID;
    [HideInInspector] public int[] baseSortingOrders;//初始层级
    private const int orderOffset = 1000;//层级偏移
    protected internal Animator anim;//动画机组件
    protected internal BoxCollider2D boxCollider;//碰撞体组件
    protected internal SpriteRenderer spriteRenderer;//渲染器
    protected internal SpriteRenderer[] spriteRenderers;//所有子类的渲染器
    
    [HideInInspector]public EntityGroup entityGroup;//阵营
    public EntityType entityType;//实体类型
    [HideInInspector] public EntityState entityState;//实体状态

    /************** 预制体固定资源 - 开始 *************/
    [Header("必要组件和设置")]
    public GameObject deployShadow;//放置的透明影子
    public GameObject entityShadow;//下方的影子

    public Image hpBar;//血条外壳
    public Image hpBarInner;//血条内部
    public Image gainBar;//收获条(尸如潮水)
    public Image gainBarInner;//收获条内部(尸如潮水)
    public Image gainBarIcon;//收获条图标
    public TextMeshProUGUI entityNameUI;//血条外壳

    public Sounds attackSounds = Sounds.无音效; //攻击音效

    public Bullet bullet;//发射的子弹,无子弹则默认为近战

    [HideInInspector] public bool hasParent;//是否有父对象,用于判断是否为皇家塔或者巨人背后的小鬼

    [HideInInspector] public GameObject parentEntity;//是否有父对象的实体

    [HideInInspector] public Vector3 lockPos;//移速为0的物体的锁定坐标,放置被别人挤走

    [HideInInspector] public NavMeshAgent agent;//AI组件

    [Header("可选设置")]
    public List<GameObject> changeGroupSkin; //会根据队伍改变皮肤的位置

    public List<Sprite> blueSkin; //蓝队对应皮肤图片
    public List<Sprite> redSkin; //红队对应皮肤图片

    [HideInInspector] public List<Buff> buffList;
    public bool fixAnim = false;//是否保持动画默认第一帧?
    public bool fixDeployShadowPos = false;//是否修整DEPLOY位置
    /************** 预制体固定资源 - 结束 *************/

    [HideInInspector] public Cell cell;//脚下格子

    public Entity aim;//目标
    public List<Entity> ignoreAims;
    public List<Entity> randomAims;
    [HideInInspector] public Entity aimNoSure;//第二目标
    [Header("属性")]
    public float hitpoint;//当前血量
    public float maxHitpoint;//最高血量
    public string entityName;//实体名字

    public float lifeTime;//存活时间
    [HideInInspector]public float lifeTimer;

    //尸潮如水限定
    [HideInInspector] public bool canGains;//是否可收获(植物)
    [HideInInspector] public bool golden;//是否僵尸为GOLDEN(增强属性和掉落奖励)

    public float moveSpeed;//移速

    public float hitTime;//攻击间隔
    [HideInInspector]public float hitTimer;
    private float aimTimer; // 更换目标计时器，暂定为反应时间与攻击间隔相同

    public float damage;//若近战,近战的伤害(子弹为null)

    public float range;//攻击范围
    public float sightRange;//视野范围,用于找目标

    public List<BuffType> avoidingBuff;//免疫的buff

    public float reflectDamage;//被攻击后反伤大小
    public BuffType reflectBuffType = BuffType.none;//被攻击后给攻击者的buff TYPE
    public float reflectBuffTime;//被攻击后给攻击者的buff时间

    [Header("偏移")]
    public float offsetY;//偏移X坐标
    public float offsetX;//偏移Y坐标
    public float bulletOffsetY;//子弹偏移X坐标
    public float bulletOffsetX;//子弹偏移Y坐标
    public float hpBaroffsetX;//血条偏移Y坐标
    public float hpBaroffsetY;//血条偏移Y坐标

    /// <summary>
    /// Entity ID MultiGame
    /// </summary>
    [Header("联机")]
    public int entityID;//多人联机的实体ID
    private float syncTimer = 0.4f;//每隔一段时间同步
    #endregion

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }
    private void Start()
    {
        //实体初始化
        if (transform.parent != null)
        {
            parentEntity = transform.parent.gameObject;
            hasParent = true;
            transform.rotation = new Quaternion(0, 0, 0,transform.rotation.w);
            agent.height += 0.5f;
            agent.radius = 0.8f;
            hpBar.rectTransform.localScale *= 1.5f;
            agent.enabled = true;
            anim.enabled = true;
            lockPos = transform.position;
            return;
        }
        changeSkin();
        updateHpBarImage();
        agent.stoppingDistance = range;
        agent.speed = moveSpeed;
        hasParent = false;
        agent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
        spriteRenderers = gameObject.getAllSR();
        if (spriteRenderers == null || spriteRenderers.Length == 0)
        {
            return;
        }
        baseSortingOrders = new int[spriteRenderers.Length];
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            baseSortingOrders[i] = spriteRenderers[i].sortingOrder;
        }
    }

    public void updateHpBarImage()
    {
        if (!hasParent && tag != "Home" && GetComponent<BossDave2>() == null && GetComponent<BossDave>() == null)
        {
            var bars = ImageManager.Instance.hpBarImages;
            if (bars.Count > 0)
            {
                hpBarInner.GetComponent<Image>().sprite = bars[entityGroup.isFriend() ? 2 : 3];
                hpBar.GetComponent<Image>().sprite = bars[1];
                hpBar.rectTransform.localScale *= 1.1f;
            }
        }
    }

    private void Update()
    {
        //更新
        switch (entityState)
        {
            case EntityState.disable:
                disableUpdate();
                break;
            case EntityState.enable:
                enableUpdate();
                break;
        }
    }
    private void disableUpdate()
    {
    }
    private void enableUpdate()
    {
        if (Utils.scene == "Game_Infinite") infiniteModeUpdate();//是否尸潮如水模式

        if (GetComponent<MinerZombie>() != null )
        {
            if (GetComponent<MinerZombie>().inMining)
            {
                GetComponent<MinerZombie>().mine();
                return;
            }
        }

        if (tag != "Home") entityWalk();
        if (buffList.Count != 0 && hitpoint <= 0) BuffManager.Instance.clearBuff(this);
        hpBarUpdate();
        gainBarUpdate();
        changeSkin();
        if (lifeTime != 0 && tag != "Home" && !hasParent && (Utils.scene == "Game" || Utils.scene == "Game_MultiPlayer"))
        {
            changeHitpoint((maxHitpoint / lifeTime) * Time.deltaTime,null,null,true);
        }

        if (spriteRenderers == null || spriteRenderers.Length == 0)
        {
            return;
        }
        Vector2 colliderPos2 = boxCollider.bounds.center;
        float yPos = colliderPos2.y;
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i].gameObject.tag == "Shadow") continue;
            spriteRenderers[i].sortingLayerName = "Entity";
            int dynamicOrder = baseSortingOrders[i] - Mathf.RoundToInt(yPos * orderOffset);
            spriteRenderers[i].sortingOrder = dynamicOrder + (moveSpeed != 0 ? 10 : 0);
        }
    }
    public void transitionToDisable() //转为disable状态
    {
        entityState = EntityState.disable;
        if (tag != "Home") {
            agent.enabled = GetComponent<MinerZombie>() != null;
            entityShadow.SetActive(false);
            if (fixAnim)
            {
                this.fixAnimator();
            }
            else
            {
                anim.enabled = false;
            }
        }
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer spriteRenderer in spriteRenderers)
        {
            if (spriteRenderer.gameObject.tag == "Shadow") continue;
            spriteRenderer.sortingLayerName = GetComponent<MinerZombie>() == null ? "Other" : "Entity";
        }
        if (tag == "Home") transitionToEnable();
    }
    public void transitionToEnable()//转为enable状态
    {
        entityState = EntityState.enable;
        if (tag != "Home")
        {
            agent.enabled = true;
            anim.enabled = true;
            entityShadow.SetActive(true);
            deployShadow.SetActive(false);
            agent.enabled = true;
        }
    }
    /// <summary>
    /// 用于掉血、加血
    /// </summary>
    /// <param name="damage">血量变化/伤害</param>
    /// <returns>操作后实体是否已死亡</returns>
    public bool changeHitpoint(float damage,Bullet damageBullet = null,Entity damager = null,bool deltaTimeDamage = false)
    {
        //根据反伤伤害进行反伤
        if (damager != null && (reflectDamage != 0 || reflectBuffType != BuffType.none))
        {
            if (!damager.hasParent && damager.hitpoint > 0)
            {
                BuffManager.Instance.addBuff(damager, reflectBuffTime, reflectBuffType);
                damager.changeHitpoint(reflectDamage);
            }
        }
        if (this.isZombie() && GetComponent<ConeZombie>() != null)
        {
            if (GetComponent<ConeZombie>().hasArmor && GetComponent<ConeZombie>().armorHp > 0)//判断是否有防具
            {
                GetComponent<ConeZombie>().armorHp -= damage;
            }
            else hitpoint -= damage;
        }
        else if (this.isZombie() && GetComponent<BucketZombie>() != null)
        {
            if (GetComponent<BucketZombie>().hasArmor && GetComponent<BucketZombie>().armorHp > 0)//判断是否有防具
            {
                GetComponent<BucketZombie>().armorHp -= damage;
            }
            else hitpoint -= damage;
        }
        else if (this.isZombie() && GetComponent<MakeupZombie>() != null)
        {
            if (GetComponent<MakeupZombie>().hasArmor && GetComponent<MakeupZombie>().armorHp > 0)//判断是否有防具
            {
                GetComponent<MakeupZombie>().armorHp -= damage;
            }
            else hitpoint -= damage;
        }
        else if (this.isZombie() && GetComponent<PaperZombie>() != null)
        {
            if (GetComponent<PaperZombie>().hasShield && GetComponent<PaperZombie>().shieldHitpoint > 0)//判断是否有报纸
            {
                if(damageBullet == null)
                {
                    GetComponent<PaperZombie>().shieldHitpoint -= damage;
                }
                else
                {
                    if(damageBullet.flyMode == 2) hitpoint -= damage;
                    else GetComponent<PaperZombie>().shieldHitpoint -= damage;
                }
            }
            else hitpoint -= damage;
        }
        else
        {
            if (GetComponent<WallNut>() != null) damage *= 0.5f;
            hitpoint -= damage;
        }

        if (hasParent)
        {
            if (parentEntity.tag == "Tower")
            {
                var tower = parentEntity.GetComponent<Tower>();
                if (SceneManager.GetActiveScene().name == "Game_Infinite") DialogKingShopFix.Instance.updateFixUI();
                tower.towerHp = hitpoint;
                if (tower.towerHp <= 0)
                {
                    tower.towerBreak();
                }
            }
        }
        if (tag == "Home" && SceneManager.GetActiveScene().name == "Game_Infinite")
        {
            if (entityGroup == EntityGroup.enemy) DataManager.Instance.data.scoreSRCS += damage  * (1 + DataManager.Instance.data.towerLevel * 0.1f);
            DialogKingShopFix.Instance.updateFixUI();
        }
        if (hitpoint > maxHitpoint)
        {
            hitpoint = maxHitpoint;
        }
        updateHpBar();

        //判定死亡
        if (hitpoint <= 0)
        {
            hpBar.gameObject.SetActive(false);
            agent.speed = 0;
            if (agent.isOnNavMesh) agent.isStopped = true;
            agent.radius = 0.001f;
            agent.height = 0.001f;
            agent.enabled = false;
            if (tag != "Home") anim.SetBool("Die", true);
            else entityDie();
            boxCollider.enabled = false;
            return true;
        }
        return false;
    }
    /// <summary>
    /// 实体死亡
    /// </summary>
    public void entityDie()
    {
        if (tag == "Home")
        {
            if (entityGroup == EntityGroup.friend)
            {
                GameManager.Instance.gameOver(EntityGroup.enemy);
            }
            if (entityGroup == EntityGroup.enemy && GameManager.Instance.level != 8)
            {
                GameManager.Instance.gameOver(EntityGroup.friend);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void modeSet()
    {
        if (Utils.scene == "Game_Infinite")//尸潮如水
        {
            if (moveSpeed == 0 && tag != "Home")
            {
                lifeTime = 300;
                maxHitpoint *= 3;
                hitpoint = maxHitpoint;
                canGains = true;
            }
            else
            {
                canGains = false;
            }
        }
    }
    private void infiniteModeUpdate()
    {
        if (canGains)
        {
            var delta = Time.deltaTime;
            lifeTimer += delta;

            if (lifeTimer >= lifeTime)
            {
                gain();
            }
        }
    }
    public void updateHpBar()
    {
        if (hpBar != null && hpBarInner != null)
        {
            //选择启用护甲血条
            if (GetComponent<ConeZombie>() != null)
            {
                if (GetComponent<ConeZombie>().hasArmor)
                {
                    hpBarInner.fillAmount = GetComponent<ConeZombie>().armorHp / GetComponent<ConeZombie>().maxArmorHp;
                }
                else hpBarInner.fillAmount = hitpoint / maxHitpoint;
            }
            else if (GetComponent<BucketZombie>() != null)
            {
                if (GetComponent<BucketZombie>().hasArmor)
                {
                    hpBarInner.fillAmount = GetComponent<BucketZombie>().armorHp / GetComponent<BucketZombie>().maxArmorHp;
                }
                else hpBarInner.fillAmount = hitpoint / maxHitpoint;
            }
            else if (GetComponent<MakeupZombie>() != null)
            {
                if (GetComponent<MakeupZombie>().hasArmor)
                {
                    hpBarInner.fillAmount = GetComponent<MakeupZombie>().armorHp / GetComponent<MakeupZombie>().maxArmorHp;
                }
                else hpBarInner.fillAmount = hitpoint / maxHitpoint;
            }
            else hpBarInner.fillAmount = hitpoint / maxHitpoint;
        }
    }
    private void changeSkin()
    {
        foreach (GameObject gameObject in changeGroupSkin)
        {
            if (entityGroup == EntityGroup.enemy)
            {
                if (gameObject.GetComponent<SpriteRenderer>().sprite == null) continue;
                gameObject.GetComponent<SpriteRenderer>().sprite = redSkin[changeGroupSkin.IndexOf(gameObject)];
            }
            else if (entityGroup == EntityGroup.friend)
            {
                if (gameObject.GetComponent<SpriteRenderer>().sprite == null) continue;
                gameObject.GetComponent<SpriteRenderer>().sprite = blueSkin[changeGroupSkin.IndexOf(gameObject)];
            }
        }
    }
    /// <summary>
    /// 收获事件
    /// </summary>
    private void gain()
    {
        if (hasParent) return;
        lifeTimer= -999;

        DataManager.Instance.data.scoreSRCS += 40;
        DataManager.Instance.savePlayerData();
        for (int i = 0; i < 5; i++)
        {
            GameObject breakEff = Instantiate(GameManager.Instance.coinEffect, transform.position, Quaternion.identity);
        }
        Sounds.coin_click.play();
        entityDie();
    }
    /// <summary>
    /// 找最近(第二近)的实体目标
    /// </summary>
    public Entity findingClosestAim()
    {
        if (entityState == EntityState.disable || sightRange == 0) return null;

        float closestDistance = 999;
        GameObject closestAim = null;

        GameObject[] allEntities = GameObject.FindGameObjectsWithTag("Entity");

        foreach (GameObject entityObject in allEntities)
        {
            if (entityObject == null || !entityObject.activeSelf)
                continue;

            Entity entity = entityObject.GetComponent<Entity>();

            if(ignoreAims != null)
            {
                if (ignoreAims.Count != 0)
                {
                    if (ignoreAims.Contains(entity)) continue;
                }
            }

            if(aim != null)
            {
                if (entity == aim) continue;
                if (SceneManager.GetActiveScene().name == "Game_Infinite")
                {
                    if(aim == GameManager.Instance.home2)
                    {
                        if (entity == aim) continue;
                    }
                }
            }

            if (entity == null || entity.hitpoint <= 0 || BuffManager.Instance.hasBuff(entity, BuffType.Bomb))
                continue;

            if(entity.entityType == EntityType.MinerZombie || entity.entityType == EntityType.MinerZombie2)
            {
                if (entity.GetComponent<MinerZombie>().inMining) continue;
            }

            if (entityObject == gameObject || entity.entityState == EntityState.disable || entity.entityGroup == entityGroup)
                continue;

            //坚果会成为优先攻击目标
            if (entity.entityType == EntityType.WallNut && entity.boxCollider.dist(boxCollider) <= range) return entity;

            float distance = Vector3.Distance(entityObject.transform.position, transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestAim = entityObject;

                if (distance > sightRange)
                    continue;
            }
        }

        if (closestAim != null)
            return closestAim.GetComponent<Entity>();

        if (hasParent)
            return null;

        var gm = GameManager.Instance;
        if (gm.enemyTowerCount > 0 && entityGroup == EntityGroup.friend)
        {
            if (SceneManager.GetActiveScene().name == "Game")
            {
                if (gm.tower3 == null && gm.tower4 != null) return gm.tower4.GetComponent<Tower>().attachEntity;
                else if (gm.tower3 != null && gm.tower4 == null) return gm.tower3.GetComponent<Tower>().attachEntity;
                else if(gm.tower3 == null && gm.tower4 == null && GameManager.Instance.level == 8) return null;
                else
                {
                    if (Vector3.Distance(gm.tower3.transform.position, transform.position) <= Vector3.Distance(gm.tower4.transform.position, transform.position))
                    {
                        return gm.tower3.GetComponent<Tower>().attachEntity;
                    }
                    else
                    {
                        return gm.tower4.GetComponent<Tower>().attachEntity;
                    }
                }
            }
            else return null;
        }
        else if (gm.friendTowerCount > 0 && entityGroup == EntityGroup.enemy)
        {
            if(gm.tower1 == null)return gm.tower2.GetComponent<Tower>().attachEntity;
            if(gm.tower2 == null) return gm.tower1.GetComponent<Tower>().attachEntity;
            if (Vector3.Distance(gm.tower1.transform.position, transform.position) <= Vector3.Distance(gm.tower2.transform.position, transform.position))
            {
                return gm.tower1.GetComponent<Tower>().attachEntity;
            }
            else
            {
                return gm.tower2.GetComponent<Tower>().attachEntity;
            }
        }
        else
        {
            if (entityGroup == EntityGroup.friend)
            {
                if (SceneManager.GetActiveScene().name == "Game" || Utils.scene == "Game_MultiPlayer") return gm.home2.GetComponent<Entity>();
                else return null;
            }
            else
                return gm.home1.GetComponent<Entity>();
        }
    }

    /// <summary>
    /// 走路,同时寻找目标,攻击
    /// </summary>
    private void entityWalk()
    {
        if (hasParent || moveSpeed == 0) transform.position = lockPos;
        if (aim == null || aim.hitpoint <= 0) // 无目标或目标已死亡的，寻找新目标
        {
            if(Utils.scene == "Game_Infinite" && GameManager.Instance.enemyEntityCount <= 0)
            {
                if (GameManager.Instance.home2 == null) return;
                aim = GameManager.Instance.home2.GetComponent<Entity>();
                return;
            }
            aimNoSure = findingClosestAim();
            if (aimNoSure != null)
            {
                hitTimer = 0;
                aim = aimNoSure;
            }
            return;
        }
        else
        {
            aimTimer += Time.deltaTime;
            if (aimTimer >= hitTime) // 延时选择目标
            {
                aimTimer = 0;
                aimNoSure = findingClosestAim();
                if (aimNoSure != null)
                {
                    if(aimNoSure.entityType == EntityType.WallNut && aim.entityType != EntityType.WallNut && aimNoSure.boxCollider.dist(boxCollider) <= range)
                    {
                        hitTimer = 0;
                        aim = aimNoSure;
                    }
                    else if (aimNoSure.boxCollider.dist(boxCollider) + 0.1f < aim.boxCollider.dist(boxCollider) && !anim.GetBool("attacking") && aim.entityType != EntityType.WallNut)
                    {
                        hitTimer = 0;
                        aim = aimNoSure;
                    }
                }
            }
        }
        if (aim == null || aim.hitpoint <= 0 || hitpoint <= 0 || BuffManager.Instance.hasBuff(aim, BuffType.Bomb))
        {
            aim = findingClosestAim();
            hitTimer = 0;
            anim.SetBool("attacking", false);
        }
        if(hitpoint > 0)
        {
            float scaleX = transform.localScale.x;
            if (!hasParent && !this.isZombie())
                scaleX = Math.Abs(transform.localScale.x) * (transform.position.x - aim.transform.position.x < 0 ? 1 : -1);
            if (this.isZombie())
                scaleX = Math.Abs(transform.localScale.x) * (transform.position.x - aim.transform.position.x < 0 ? -1 : 1);

            if (scaleX != transform.localScale.x)
                transform.localScale = new Vector3(scaleX, transform.localScale.y, transform.localScale.z);
        }
        hitTimer += Time.deltaTime;
        if (aim == null) return;
        var distanceToAim = aim.boxCollider.dist(boxCollider);
        if(aim == GameManager.Instance.home2 && GameManager.Instance.enemyEntityCount > 0 && Utils.scene == "Game_Infinite")//防止老吃房子
        {
            aimNoSure = findingClosestAim();
            if (aimNoSure != null)
            {
                hitTimer = 0;
                anim.SetBool("attacking", false);
                if (agent.enabled && agent.isOnNavMesh) agent.isStopped = true;
                aim = aimNoSure;
            }
            return;
        }
        if (hitTimer >= hitTime)
        {
            if (distanceToAim <= range && hitpoint > 0)
            {
                bool attackSoundFlag = true;

                anim.SetTrigger("attack");
                anim.SetBool("attacking", true);

                if (bullet == null && GetComponent<Gargantuar>() == null)
                {
                    bool dead = aim.changeHitpoint(damage,null,this);
                    if (dead)
                    {
                        if (entityType.isZombie() && !aim.entityType.isZombie())
                        {
                            attackSoundFlag = false;
                            Sounds.gulp.playWithPitch(UnityEngine.Random.Range(0.75f, 1.1f));
                        }
                        anim.SetBool("attacking", false);
                        aim = null;
                        hitTimer = 0;
                        if (agent.enabled && agent.isOnNavMesh) agent.isStopped = true;
                        return;
                    }
                }
                if (attackSoundFlag) attackSounds.playWithPitch();
                hitTimer = 0;
            }
        }
        if (distanceToAim > range)
        {
            if (anim.GetBool("attacking")) anim.SetBool("attacking", false);

            if (!hasParent && moveSpeed != 0)
            {
                if (agent.enabled && agent.isOnNavMesh)
                {
                    agent.SetDestination(aim.getEntityBoxColliderPos());
                    agent.isStopped = false;
                }
            }
        }
        else
        {
            if (agent.enabled && agent.isOnNavMesh) agent.isStopped = true;
        }
        if (aim.hitpoint <= 0) aim = null;
    }
    /// <summary>
    /// 发射子弹
    /// </summary>
    /// <param name="bullet">子弹，不能为 null</param>
    public bool shoot(Bullet bullet = null)
    {
        if (aim == null) return false;
        if (bullet == null)
        {
            if (this.bullet == null) return false;
            bullet = this.bullet;
        }

        bullet.GetComponent<Bullet>().shooter = this;

        if (GetComponent<Gargantuar>() != null) GetComponent<Gargantuar>().hasSon = false;
        if (GetComponent<GoblinGiant>() != null) GetComponent<GoblinGiant>().hasSon = false;

        Vector3 shootPos = transform.position;
        if (hasParent)
        {
            shootPos.x += bulletOffsetX * (parentEntity.transform.localScale.x >= 0 ? -1 : 1);
        }
        else
        {
            shootPos.x += (transform.localScale.x >= 0 ? bulletOffsetX : bulletOffsetX * -1f);
        }
        shootPos.y += bulletOffsetY;
        GameObject shootBullet = Instantiate(bullet.gameObject, shootPos, Quaternion.identity);
        shootBullet.transform.position = shootPos;
        shootBullet.GetComponent<Bullet>().direction = (aim.getEntityBoxColliderPos() - shootPos) / (aim.getEntityBoxColliderPos() - shootPos).magnitude;
        if (GetComponent<Gargantuar>() == null && GetComponent<GoblinGiant>() == null) shootBullet.GetComponent<Bullet>().flyRange = range * (shootBullet.GetComponent<Bullet>().flyMode == 1 ? 1 : 2);
        else shootBullet.GetComponent<Bullet>().flyRange = 20;
        return true;
    }

    /// <summary>
    /// 血条跟随
    /// </summary>
    private void hpBarUpdate()
    {
        if (hasParent) return;
        if (!DataManager.Instance.data.showHpBar || BuffManager.Instance.hasBuff(this, BuffType.Bomb) || hitpoint <= 0)
        {
            hpBar.gameObject.SetActive(false);
            return;
        }
        hpBar.gameObject.SetActive(true);
        Vector3 offsetPos = transform.position;

        if (tag != "Home" && !this.isZombie())//是不是植物
        {
            offsetPos.x += 0.4f;
        }

        else if (tag == "Home") offsetPos.x += ((float)((float)Screen.width/ (float)Screen.height) < (1920f/1080f) ? (entityGroup == EntityGroup.friend ? 1f : -1f) : (entityGroup == EntityGroup.friend ? 0.01f : -0.01f));

        else if (this.isZombie()) offsetPos.x += 0.3f;

        else offsetPos.x += (parentEntity.transform.localScale.x >= 0 ? 0.5f : -0.5f);

        offsetPos.y += hpBaroffsetY; offsetPos.x += hpBaroffsetX;
        Utils.uiMove(hpBar.gameObject, offsetPos);
    }
    private void gainBarUpdate()
    {
        if (SceneManager.GetActiveScene().name == "Game_Infinite")
        {
            if(canGains && moveSpeed == 0)
            {
                if (hasParent || tag == "Home") return;
                if (gainBar == null || gainBarInner == null) return;

                gainBarInner.fillAmount = lifeTimer / lifeTime;
                gainBarIcon.sprite = ImageManager.Instance.gainBarIcon[0];
                Vector3 offsetPos = transform.position;
                offsetPos.y += hpBaroffsetY - 0.25f; offsetPos.x += hpBaroffsetX + 0.4f;
                Utils.uiMove(gainBar.gameObject, offsetPos);
                gainBar.gameObject.SetActive(true);
            }
        }
    }
    /// <summary>
    /// 更新实体脚下的格子
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.tag == "Cell" && entityState == EntityState.enable)
        {
            cell = other.GetComponent<Cell>();
            if (moveSpeed == 0)
            {
                if (hasParent && !cell.towerCell) return;
                cell.currentEntity = this;
            }
        }
    }
    
}
