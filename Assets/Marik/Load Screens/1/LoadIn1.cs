using UnityEngine;
using UnityEngine.UIElements;

public class LoadIn1 : MonoBehaviour
{
    [SerializeField] float sizeSpeed;
    [SerializeField] float rotateSpeed;
    [SerializeField] RectTransform rect;
    void Start()
    {
        rect = GetComponent<RectTransform>();
    }

    void FixedUpdate()
    {
        rect.Rotate(0, 0 ,1);
        rect.localScale = new Vector2(sizeSpeed + rect.localScale.x, sizeSpeed + rect.localScale.y);
        if (rect.localScale.x < 0)
        {
            Destroy(gameObject);
        }
    }
}
