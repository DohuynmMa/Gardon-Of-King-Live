using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System;
/// <summary>
/// ]2B UNITY
/// </summary>
public class GatlingPeaShooter : MonoBehaviour
{
    private Entity entity;
    private int o1 = 14, o2 = 13, o3 = 12, o4 = 11;
    public int temp1, temp2, temp3, temp4;
    private void Start()
    {
        DOVirtual.DelayedCall(0.5f, () =>
        {
            entity = GetComponent<Entity>();
            foreach (int o in entity.baseSortingOrders)
            {
                if (o == o1) temp1 = Array.IndexOf(entity.baseSortingOrders, o);
                if (o == o2) temp2 = Array.IndexOf(entity.baseSortingOrders, o);
                if (o == o3) temp3 = Array.IndexOf(entity.baseSortingOrders, o);
                if (o == o4) temp4 = Array.IndexOf(entity.baseSortingOrders, o);
            }
        });
    }

    public void fixAnim1()
    {
        if (!tempEnable()) return;
        backOrder();
        entity.baseSortingOrders[temp1] = entity.baseSortingOrders[temp4] + 1;
        entity.baseSortingOrders[temp2] = entity.baseSortingOrders[temp4];
        entity.baseSortingOrders[temp3] = entity.baseSortingOrders[temp4] - 1;
        backOrder();
    }
    public void fixAnim2()
    {
        if (!tempEnable()) return;
        backOrder();
        entity.baseSortingOrders[temp2] = entity.baseSortingOrders[temp1] + 1;
        entity.baseSortingOrders[temp3] = entity.baseSortingOrders[temp1];
        entity.baseSortingOrders[temp4] = entity.baseSortingOrders[temp1] - 1;
    }
    public void fixAnim3()
    {
        if (!tempEnable()) return;
        backOrder();
        entity.baseSortingOrders[temp3] = entity.baseSortingOrders[temp2] + 1;
        entity.baseSortingOrders[temp4] = entity.baseSortingOrders[temp2];
        entity.baseSortingOrders[temp1] = entity.baseSortingOrders[temp2] - 1;
    }
    public void fixAnim4()
    {
        if (!tempEnable()) return;
        backOrder();
        entity.baseSortingOrders[temp4] = entity.baseSortingOrders[temp3] + 1;
        entity.baseSortingOrders[temp1] = entity.baseSortingOrders[temp3];
        entity.baseSortingOrders[temp2] = entity.baseSortingOrders[temp3] - 1;
    }
    private void backOrder()
    {
        if (!tempEnable()) return;
        entity.baseSortingOrders[temp1] = o1;
        entity.baseSortingOrders[temp2] = o2;
        entity.baseSortingOrders[temp3] = o3;
        entity.baseSortingOrders[temp4] = o4;
    }
    private bool tempEnable()
    {
        return temp1 != 0 && temp2 != 0 && temp3 != 0 && temp4 != 0;
    }
}
