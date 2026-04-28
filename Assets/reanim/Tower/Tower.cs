using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Assets.Scripts.Utils;
public class Tower : MonoBehaviour
{
    public int towerID;
    public float towerHp;
    public float towerMaxHp;
    public float attackTime;
    public float attackRange;
    public float sigahtRange;
    public float costPoint;
    private float costPointTimer;
    public Entity attachEntity;
    private GameObject attachEntityHpBar;
    public GameObject trueHpBar;
    public Image trueHpBarInner;
    public Image costPointIcon;
    public GameObject trueHpBarIcon;

    public GameObject towerBombEffect;

    public float offsetX;
    public float offsetY;
    public EntityGroup entityGroup;
    public Sprite friendSkin;
    public Sprite enemySkin;
    Vector3 offsetPos;
    private void Update()
    {
        updateHpBar();
        costPointUpdate();
        if (!DataManager.Instance.data.showHpBar)
        {
            trueHpBar.gameObject.SetActive(false);
            return;
        }
        trueHpBar.gameObject.SetActive(true);
        Utils.uiMove(trueHpBar, offsetPos);
    }
    public void updateHpBar()
    {
        trueHpBarInner.fillAmount = towerHp / towerMaxHp;
    }
    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "Game" || SceneManager.GetActiveScene().name == "Game_MultiPlayer")
        {
            if (entityGroup == EntityGroup.enemy)
            {
                GetComponent<SpriteRenderer>().sprite = enemySkin;
                transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
            }
            else
            {
                GetComponent<SpriteRenderer>().sprite = friendSkin;
            }
        }

        offsetPos = transform.position;

        offsetPos.x += (entityGroup == EntityGroup.friend ? -0.6f : 0.6f);
        offsetPos.y += (tag == "Home" ? 4f : 0.6f);

        trueHpBar.GetComponent<RectTransform>().localScale *= 0.5f;

        var image = trueHpBarIcon.GetComponent<Image>();
        var hpIcons = trueHpBarIcon.GetComponent<Entity_Hp_Icon>();
        if (entityGroup == EntityGroup.friend) image.sprite = ImageManager.Instance.hpBarIcon[2];
        else image.sprite = ImageManager.Instance.hpBarIcon[3];
    }
    public void towerBreak()
    {
        if (attachEntity.anim != null)
        {
            attachEntity.anim.SetBool("Die", true);
        }
        for (int i = 0; i < 40; i++)//±¬Õ¨ÌØÐ§
        {
            GameObject breakEff = GameObject.Instantiate(towerBombEffect, transform.position, Quaternion.identity);
            breakEff.GetComponent<Animator>().speed *= 0.3f;
            breakEff.GetComponent<SpriteRenderer>().sprite = ImageManager.Instance.crowns[entityGroup == EntityGroup.friend ? 0 : 1];
        }
        CameraManager.Instance.shake(0.1f);
        Sounds.·ÀÓùËþ±¬Õ¨.play();

        if (entityGroup == EntityGroup.friend)
        {
            if (GameManager.Instance.home1.GetComponent<Home>().homeState == HomeState.Disactivate) GameManager.Instance.home1.GetComponent<Home>().transitionToActivate();
            GameManager.Instance.friendTowerCount--;
        }
        if (entityGroup == EntityGroup.enemy)
        {
            if (GameManager.Instance.home2.GetComponent<Home>().homeState == HomeState.Disactivate) GameManager.Instance.home2.GetComponent<Home>().transitionToActivate();
            GameManager.Instance.enemyTowerCount--;
        }
        switch (towerID)
        {
            case 1:
                GameManager.Instance.tower1 = null;
                break;
            case 2:
                GameManager.Instance.tower2 = null;
                break;
            case 3:
                GameManager.Instance.tower3 = null;
                break;
            case 4:
                GameManager.Instance.tower4 = null;
                break;
            default:
                break;
        }
        Destroy(gameObject);
    }
    public void updateTranslate()
    {
        int nowLevel = DataManager.Instance.data.towerLevel;

        GetComponent<SpriteRenderer>().sprite = ImageManager.Instance.towerSkins[nowLevel - 1];
        switch (nowLevel)
        {
            case 1:
                towerMaxHp = 90;
                break;
            case 2:
                towerMaxHp = 105;
                break;
            case 3:
                towerMaxHp = 120;
                break;
            case 4:
                towerMaxHp = 135;
                break;
            case 5:
                towerMaxHp = 150;
                break;
            case 6:
                towerMaxHp = 200;
                break;
        }
    }
    public void putEntity(Vector3 currentPos,EntityType type)
    {
        Entity currentEntity = Instantiate(HandManager.Instance.getEntityPrefeb(type), currentPos, Quaternion.identity);
        setCostPoint(type);
        currentEntity.maxHitpoint = towerMaxHp;
        currentEntity.hitpoint = towerHp;

        var boxCollider = currentEntity.GetComponent<BoxCollider2D>();

        currentEntity.entityGroup = entityGroup;
        currentEntity.transform.parent = transform;
        currentEntity.moveSpeed = 0;
        currentEntity.lifeTime = 0;

        currentEntity.GetComponent<Animator>().enabled = true;

        currentEntity.entityState = EntityState.enable;
        currentEntity.deployShadow.SetActive(false);
        currentEntity.entityShadow.SetActive(false);
        Vector2 colliderPos2 = boxCollider.bounds.center;
        float yPos = colliderPos2.y;
        SpriteRenderer[] spriteRenderers = currentEntity.GetComponentsInChildren<SpriteRenderer>(true);
        foreach (SpriteRenderer spriteRenderer in spriteRenderers)
        {
            if (spriteRenderer.gameObject.tag == "Shadow") continue;
            int baseSortOrder = spriteRenderer.sortingOrder;
            int dynamicOrder = baseSortOrder - Mathf.RoundToInt(yPos * 1000);
            spriteRenderer.sortingOrder = dynamicOrder;
            GetComponent<SpriteRenderer>().sortingOrder = dynamicOrder - 1;
        }
        for (int i = 0; i < attachEntity.transform.childCount; i++)
        {
            Transform childTransform = attachEntity.transform.GetChild(i);
            if (childTransform.CompareTag("HpBar"))
            {
                attachEntityHpBar = attachEntity.transform.GetChild(i).gameObject;
            }
        }
        attachEntityHpBar.SetActive(false);
        attachEntity = currentEntity;
    }
    private void setCostPoint(EntityType entityType)
    {
        switch (entityType)
        {
            case EntityType.PeaShooter:
                costPoint = 0;
                break;
            case EntityType.SunFlower:
                costPoint = 1;
                break;
            case EntityType.Cabbage:
                costPoint = 0;
                break;
            case EntityType.WallNut:
                costPoint = 0;
                break;
            case EntityType.SnowPeaShooter:
                costPoint = 1;
                break;
            case EntityType.GatlingPeaShooter:
                costPoint = 2;
                break;
            case EntityType.Cornpult:
                costPoint = 0;
                break;
            case EntityType.Watermelon:
                costPoint = 2;
                break;
            case EntityType.Npeashooter:
                costPoint = 1;
                break;
            case EntityType.IceMelon:
                costPoint = 3;
                break;
            case EntityType.LittleWolf:
                costPoint = 2;
                break;
        }
        costPointIcon.gameObject.SetActive(costPoint != 0);
    }
    private void costPointUpdate()
    {
        if (costPoint == 0) return;
        costPointTimer += Time.deltaTime;
        costPointIcon.fillAmount = costPointTimer / 30f;
        if (costPointTimer >= 30 && SunManager.Instance.sunPoint >= costPoint)
        {
            SunManager.Instance.changeSun(costPoint * -1f / (GameManager.Instance.friendTowerCount != 0 ? GameManager.Instance.friendTowerCount : 2f));
            costPointTimer = 0;
            //todo ¿Û·ÑÌØÐ§
        }
    }
}
