using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public enum EntityType
{
    PeaShooter,
    NormalZombie,
    ImpZombie,
    SunFlower,
    ConeZombie,
    BucketZombie,
    WallNut,
    Cabbage,
    Gargantuar,
    GoblinImp,
    GoblinGargantuar,
    Npeashooter,
    GatlingPeaShooter,
    Watermelon,
    MinerZombie,
    SnowPeaShooter,
    Cornpult,
    PaperZombie,
    MakeupZombie,
    MinerZombie2,
    IceMelon,
    LittleWolf,
    TwinSunFlower,
    Catty
}
public static class EntityTypeHelper
{
    /// <summary>
    /// 该实体是否属于僵尸 (从 entityType 上判断)
    /// </summary>
    public static bool isZombie(this EntityType type)
    {
        return type == EntityType.NormalZombie
            || type == EntityType.ImpZombie
            || type == EntityType.ConeZombie
            || type == EntityType.BucketZombie
            || type == EntityType.Gargantuar
            || type == EntityType.GoblinImp
            || type == EntityType.GoblinGargantuar
            || type == EntityType.PaperZombie
            || type == EntityType.MakeupZombie
            || type == EntityType.MinerZombie2
            || type == EntityType.MinerZombie;
    }
    /// <summary>
    /// 该实体是否属于僵尸 (从 Component 上判断)
    /// </summary>
    public static bool isZombie(this Entity e)
    {
        if (e == null) return false;
        return e.GetComponent<Zombie>() != null
            || e.GetComponent<ImpZombie>() != null
            || e.GetComponent<ConeZombie>() != null
            || e.GetComponent<BucketZombie>() != null
            || e.GetComponent<Gargantuar>() != null
            || e.GetComponent<GoblinGiant>() != null
            || e.GetComponent<MinerZombie>() != null
            || e.GetComponent<PaperZombie>() != null
            || e.GetComponent<MakeupZombie>() != null
            || e.GetComponent<GoblinImpZombie>() != null;
    }
}
public enum BulletType
{
    Pea,
    Cabbage,
    Son,
    NPea,
    BombWallNut,
    SnowPea,
    Kernal,
    Butter,
    Melon,
    IceMelon,
    Gem
}
enum CardState
{
    WaitingForSun,
    Ready
}

public class Card : MonoBehaviour
{
    public string cardTag;
    private CardState cardState = CardState.WaitingForSun;
    public EntityType entityType;
    public GameObject cardLight;
    public GameObject cardGray;
    public Image cardMask;
    public int cardOrder = 0;


    [Header("CARD'S INFORMATION")]
    public float needSunPoint;

    public void Update()
    {
        if (SceneManager.GetActiveScene().name == "GameMenu") return;
        switch (cardState)
        {
            case CardState.WaitingForSun:
                WaitingForSunUpdate();
                break;
            case CardState.Ready:
                ReadyUpdate();
                break;
            default:
                break;
        }
    }
    void WaitingForSunUpdate()
    {
        cardMask.fillAmount = 1f - ((float)SunManager.Instance.sunPoint / (float)needSunPoint);
        if (needSunPoint <= SunManager.Instance.sunPoint) TransitionsToReady();
    }
    void ReadyUpdate()
    {
        if (needSunPoint > SunManager.Instance.sunPoint) TransitionsToWaitingSun();
    }
    public void OnClick()
    {
        if (SceneManager.GetActiveScene().name == "GameMenu") return;
        if (!CardManager.Instance.cardEnable.Contains(this)) return;
        if (needSunPoint > SunManager.Instance.sunPoint
            || HandManager.Instance.handingEntity
            || HandManager.Instance.currentEntity != null
            || HandManager.Instance.currentCard != null
            || HandManager.Instance.shovel.usingShovel)
        {
            return;
        }
        HandManager.Instance.addEntity(entityType);
        HandManager.Instance.currentCard = this;
        Sounds.SeedLift.play();
        HandManager.Instance.handingEntity = true;
        updateColor();
    }
    public void OnUp()
    {
        HandManager.Instance.addOrStopAddingEntity();
    }



    public void TransitionsToWaitingSun()
    {
        cardState = CardState.WaitingForSun;
        cardLight.SetActive(false);
        cardGray.SetActive(true);
        cardMask.gameObject.SetActive(true);
    }
    public void TransitionsToReady()
    {
        cardState = CardState.Ready;
        cardLight.SetActive(true);
        cardGray.SetActive(false);
        cardMask.gameObject.SetActive(false);
    }
    public void updateColor()
    {
        byte colorTemp = (byte)(HandManager.Instance.handingEntity ? 70 : 255);
        cardLight.GetComponent<Image>().color = new Color32(colorTemp, colorTemp, colorTemp, 255);
    }
}
