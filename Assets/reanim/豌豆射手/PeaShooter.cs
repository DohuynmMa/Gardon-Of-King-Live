using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PeaShooter : MonoBehaviour
{
    public GameObject gainBar;
    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Game_Infinite")//–ﬁ∏¥gainBarœ˚ ßŒ Ã‚
        {
            gainBar.SetActive(true);
        }
    }
}
