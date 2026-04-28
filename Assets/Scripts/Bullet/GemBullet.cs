using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.Utils;
public class GemBullet : MonoBehaviour
{
    Bullet bullet;
    private void Awake()
    {
        bullet = GetComponent<Bullet>();
    }
    private void Start()
    {
        float random = Random.Range(0.6f, 1.5f);
        GetComponent<Rigidbody2D>().AddForce(Vector2.up * (Random.Range(0, 3f)), ForceMode2D.Impulse);
        bullet.damage *= Utils.scene == "Game_MultiPlayer" ? 1 : random;
        transform.localScale *= random;
        GetComponent<SpriteRenderer>().color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
    }
}
