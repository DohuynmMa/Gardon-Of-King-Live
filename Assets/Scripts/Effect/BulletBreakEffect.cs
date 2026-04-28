using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletBreakEffect : MonoBehaviour
{
    public Vector3 direction;
    public float minScale;
    public float maxScale;
    public bool colorful;
    private void Start()
    {
        transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
        direction = new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0);
        if(minScale != maxScale)transform.localScale *= Random.Range(minScale, maxScale);
        if (colorful)
        {
            float r = Random.Range(0f, 1f);
            float g = Random.Range(0f, 1f);
            float b = Random.Range(0f, 1f);
            GetComponent<SpriteRenderer>().color = new Color(r, g, b, 1f);
        }
    }
    private void Update()
    {
        transform.Translate(direction * Time.deltaTime);
    }
    public void effectEnd()
    {
        Destroy(gameObject);
    }
}
