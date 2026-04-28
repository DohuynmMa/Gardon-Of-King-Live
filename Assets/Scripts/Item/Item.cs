using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Item : MonoBehaviour
{
   internal bool playWinMusic = false;
    private void Update()
    {
        checkPos();
    }
    private void checkPos()
    {
        Vector3 pos = transform.position; 
        if(pos.y < -4.5f)
        {
            transform.position.Set(pos.x,-4.5f,pos.z);
        }
        if(pos.y > 4f)
        {
            transform.position.Set(pos.x,4f,pos.z);
        }
        if(pos.x < -8)
        {
            transform.position.Set(-8f, pos.y, pos.z);
        }
        if (pos.x > 8)
        {
            transform.position.Set(8f, pos.y, pos.z);
        }
    }
}
