using UnityEngine;
using Assets.Scripts.Utils;
public enum HomeState
{
    Activate,
    Disactivate
}
public class Home : MonoBehaviour
{
    public HomeState homeState = HomeState.Disactivate;
    public HomeNpc npc;
    Entity entity;
    private void Awake()
    {
        entity = GetComponent<Entity>();
    }
    private void Update()
    {
        switch (homeState)
        {
            case HomeState.Activate:
                activateUpdate();
                break;
            case HomeState.Disactivate:
                disactivateUpdate();
                break;
        }
    }
    public void updateHomeTranslate()
    {
        if(entity.entityGroup == EntityGroup.enemy)
        {
            entity.hpBar.gameObject.SetActive(false);
            entity.maxHitpoint = 9999999;
            entity.hitpoint = entity.maxHitpoint;
        }
        else
        {
            int nowLevel = DataManager.Instance.data.towerLevel;
            switch (nowLevel)
            {
                case 1:
                    entity.maxHitpoint = 150;
                    break;
                case 2:
                    entity.maxHitpoint = 180;
                    break;
                case 3:
                    entity.maxHitpoint = 210;
                    break;
                case 4:
                    entity.maxHitpoint = 240;
                    break;
                case 5:
                    entity.maxHitpoint = 300;
                    break;
                case 6:
                    entity.maxHitpoint = 400;
                    break;
            }
        }
    }
    private void activateUpdate()
    {
        if (npc == null) return;
        npc.npcUpdate();
    }
    private void disactivateUpdate()
    {
        if (entity == null) return;
        if (entity.hitpoint != entity.maxHitpoint) transitionToActivate();
    }
    public void transitionToActivate()
    {
        homeState = HomeState.Activate;
        if (npc == null) return;
        npc.gameObject.SetActive(true);
        npc.GetComponent<Animator>().SetTrigger("¼¤»î");
    }
}
