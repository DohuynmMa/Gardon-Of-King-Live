using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackGround : MonoBehaviour
{
    public GameObject cloud;
    // Update is called once per frame
    void Update()
    {
        Vector3 newSize = cloud.GetComponent<SpriteRenderer>().size;
        newSize.x += Time.deltaTime * 0.4f;
        if (newSize.x > 164.9) newSize.x = 40;
        cloud.GetComponent<SpriteRenderer>().size = newSize;
    }
}
