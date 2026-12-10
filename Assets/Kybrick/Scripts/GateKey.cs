using UnityEngine;

public class GateKey : MonoBehaviour
{
    [SerializeField] public bool Active;
    [SerializeReference] private Sprite BInactive;
    [SerializeReference] private Sprite BActive;
    [SerializeReference] private SpriteRenderer Render;

    public void Activate()
    {
        Active = false;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "PBullet")
        {
            Active = false;
        }
    }
    public void Update()
    {
        if (Active)
        {
            Render.sprite = BActive;
        }
        else
        {
            Render.sprite = BInactive;
        }
    }
}
