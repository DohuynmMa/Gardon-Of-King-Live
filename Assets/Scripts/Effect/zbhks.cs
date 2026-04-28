using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class zbhks : MonoBehaviour
{
    public AudioClip startSound;
    private void Start()
    {
        Sounds.准备好开始.play();
    }
    public void effectEnd()
    {
        Destroy(gameObject);
    }
}
