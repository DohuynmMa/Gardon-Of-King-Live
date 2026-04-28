using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SunFlower : MonoBehaviour
{
    public GameObject sunPrefeb;
    public float sunCount;
    public float spawnSunDuration;
    private float spawnSunTimer;

    private void Update()
    {
        spawnSunTimer += Time.deltaTime;
        if(spawnSunTimer >= spawnSunDuration)
        {
            GetComponent<Animator>().SetTrigger("spawnSun");
            spawnSunTimer = 0;
        }
    }
    public void spawnSun()
    {
        if (sunPrefeb == null) return;
        if (GetComponent<Entity>().entityGroup == EntityGroup.friend)
        {
            Vector2 colliderPos2 = GetComponent<BoxCollider2D>().bounds.center;
            Vector3 colliderPos3 = new Vector3(colliderPos2.x, colliderPos2.y, transform.position.z);
            GameObject sun = GameObject.Instantiate(sunPrefeb, colliderPos3, Quaternion.identity);
            sun.GetComponent<Sun>().sunCount = sunCount;
            Sounds.µã»÷Ñô¹â.playWithPitch(Random.Range(0.9f, 1.1f));
        }
        else SunManager.Instance.changeEnemySun(sunCount);
    }
}
