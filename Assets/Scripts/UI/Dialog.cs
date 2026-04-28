using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dialog : MonoBehaviour
{
    public int chapter;//章节
    public int level;//关卡
    bool isTouching;
    float touchStartTime;
    private void Update()
    {
        if (Input.GetKey(KeyCode.X) || TestManager.Instance.自动快进对话) // 电脑
        {
            nextDialog();
        }

        if (Application.isMobilePlatform) // Android
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        touchStartTime = Time.time;
                        isTouching = true;
                        break;

                    case TouchPhase.Stationary:
                        if (isTouching && Time.time - touchStartTime >= 1f)
                        {
                            // 用户长按超过1秒，快进对话
                            nextDialog();
                        }
                        break;

                    case TouchPhase.Ended:
                        isTouching = false;
                        break;
                }
            }
        }
    }

    public void nextDialog()
    {
        DialogManager.Instance.count++;
    }
}
