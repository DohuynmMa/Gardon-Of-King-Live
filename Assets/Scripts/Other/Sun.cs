using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Sun : MonoBehaviour
{
    public float sunCount;
    private void Start()
    {
        transform.DOPath(new Vector3[] { DialogGamingMenu.Instance.cardAreaSun.transform.position }, 0.6f, PathType.CatmullRom).SetEase(Ease.OutQuad).OnComplete(()=> {
            SunManager.Instance.changeSun(sunCount);
            Destroy(gameObject);
        });
    }

}
