using UnityEngine;
using DG.Tweening;
using TMPro;
public class FlyingDanmaku : MonoBehaviour
{
    private void Start()
    {
        var t = GetComponent<TextMeshProUGUI>();
        transform.SetParent(GameObject.Find("DialogUI").transform.GetChild(0));
        GetComponent<RectTransform>().localPosition = new Vector3(1090, Random.Range(-530f, 530f), 0);
        GetComponent<RectTransform>().DOAnchorPos(new Vector2(-1500f, GetComponent<RectTransform>().localPosition.y), Random.Range(8f,12f)).OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }
}
