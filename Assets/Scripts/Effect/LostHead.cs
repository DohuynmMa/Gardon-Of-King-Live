using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class LostHead : MonoBehaviour
{
    public float fallingHeight;
    private void Start()
    {
        transform.DOPath(new Vector3[] { new Vector3(transform.position.x, transform.position.y + fallingHeight * 0.4f, transform.position.z) ,new Vector3(transform.position.x,transform.position.y - fallingHeight, transform.position.z) }, 1.2f, PathType.CatmullRom).SetEase(Ease.OutQuad);
    }
    public void effectEnd()
    {
        Destroy(gameObject);
    }
}
