using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;
using Assets.Scripts.Utils;
public class HandManager : MonoBehaviour
{
    public static HandManager Instance { get; private set; }

    public List<Entity> entityPrefebList;

    public Entity currentEntity;
    public Card currentCard;

    public Shovel shovel;

    public bool handingEntity;

    private void Awake()
    {
        Instance = this;
    }
    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "GameMenu")
        {
            return;
        }
        clickUpdate();
        followCursor();
    }
    /// <summary>
    /// 根据Card的Type实例化实体
    /// </summary>
    /// <param name="entityType"></param>
    /// <returns></returns>
    public bool addEntity(EntityType entityType)
    {
        if (currentEntity != null) return false;
        Entity entityPrefeb = getEntityPrefeb(entityType);
        if (entityPrefeb == null)
        {
            print("null entityprefeb");
            return false;
        }
        currentEntity = GameObject.Instantiate(entityPrefeb,transform.position,Quaternion.identity);
        currentEntity.transitionToDisable();
        return true;
    }
    protected internal void stopAddEntity()
    {
        if (currentEntity == null) return;
        Destroy(this.currentEntity.gameObject);
        handingEntity = false;
        currentEntity = null;
        if (currentCard == null) return;
        currentCard.updateColor();
        currentCard = null;
    }
    public Entity getEntityPrefeb(EntityType entityType)
    {
        foreach (Entity entity in entityPrefebList)
        {
            if (entity.entityType == entityType) return entity;
        }
        return null;
    }
    void followCursor()
    {
        if (currentEntity == null)
        {
            GameManager.Instance.cantPlace.SetActive(false);
            return;
        }
        else GameManager.Instance.cantPlace.SetActive(currentEntity.GetComponent<MinerZombie>() == null);

        //特殊处理
        if (currentEntity.GetComponent<SunFlower>() != null)
        {
            currentEntity.transform.localScale = new Vector3(0.18f,0.18f,0.18f);
        }

        if (currentEntity.cell != null && (currentEntity.cell.currentEntity == null || currentEntity.moveSpeed != 0) && (currentEntity.cell.cellState == CellState.enable || (currentEntity.GetComponent<MinerZombie>() != null && currentEntity.cell.cellArea != 4)))
        {
            Vector2 colliderPos2 = currentEntity.cell.GetComponent<BoxCollider2D>().bounds.center;
            Vector3 colliderPos3 = new Vector3(colliderPos2.x, colliderPos2.y, 0);
            if (currentEntity.fixDeployShadowPos)
            {
                colliderPos3.x += currentEntity.offsetX;
                colliderPos3.y += currentEntity.offsetY;
            }
            currentEntity.deployShadow.transform.position = colliderPos3;
            currentEntity.deployShadow.SetActive(true);
        }
        else currentEntity.deployShadow.SetActive(false);
        moveToMouse(currentEntity);
    }
    public void shovelFollow()
    {
        if (shovel == null) return;
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPosition.z = 0;
        shovel.transform.position = mouseWorldPosition;
    }
    /// <summary>
    /// 将实体放置到指定Cell上
    /// </summary>
    /// <param name="cell"></param>
    public void onCellMouseUp(Cell cell)
    {
        if (currentEntity == null || currentCard == null) return;
        bool isSuccess = cell.addEntityByHand(currentEntity, EntityGroup.friend);
        if (isSuccess)
        {
            currentEntity = null;
        }
    }
    /// <summary>
    /// Android/Windows 识别点击
    /// </summary>
    /// <returns></returns>
    public static bool onClick()
    {
        return Application.isMobilePlatform ? (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began) : Input.GetMouseButtonDown(0);
    }
    public static bool onUp()
    {
        return Input.GetMouseButtonUp(0);
    }
    private void clickUpdate()
    {
        if (SceneManager.GetActiveScene().name == "GameMenu") return;
        if (onClick() || onUp())
        {
            addOrStopAddingEntity();
        }
    }
    public void addOrStopAddingEntity()
    {
        //阳光不足
        if (currentCard != null)
        {
            if (currentCard.needSunPoint > SunManager.Instance.sunPoint)
            {
                stopAddEntity();
                return;
            }
        }
        if (handingEntity)
        {
            if (currentEntity != null)
            {
                moveToMouse(currentEntity);
                DOVirtual.DelayedCall(0.005f, () =>
                {
                    currentEntity.cell.OnUp();
                    if(Utils.scene != "Game_MultiPlayer")
                    {
                        bool isSuccess = addEntity(currentCard.entityType);
                        if (isSuccess)
                        {
                            SunManager.Instance.changeSun(currentCard.needSunPoint * -1);
                            currentCard.TransitionsToWaitingSun();
                        }
                        else
                        {
                            print("添加实体失败");
                        }
                    }
                    stopAddEntity();
                });
                return;
            }
        }
        stopAddEntity();
    }
    /// <summary>
    /// 把实体移动到鼠标
    /// </summary>
    /// <param name="entity"></param>
    public void moveToMouse(Entity entity)
    {
        if (entity == null) return;
        if (Application.isMobilePlatform)
        {
            Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position);
            mouseWorldPosition.z = 0; mouseWorldPosition.y -= 0.3f;
            entity.transform.position = mouseWorldPosition;
        }
        else
        {
            Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPosition.z = 0; mouseWorldPosition.y -= 0.3f;
            entity.transform.position = mouseWorldPosition;
        }
    }
}
