using System.Collections.Generic;
using Unity.Tutorials.Editor;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerBulletBase : MonoBehaviour
{
    [Header("Affected by Gun")]
    [SerializeField] public float damage;
    [SerializeField] public float defenceShred;
    [SerializeField] public float defenceIgnore;
    [SerializeField] public int pierce;
    [SerializeField] public float bulletLifetime;

    [Header("Collision")]
    [SerializeField] public List<string> tagsLayersCollisionNames;
    [SerializeField] public List<string> tagsLayersIgnorCollisionNames;
    [SerializeField] public bool ignoredCollisionsTakePierce;

    //[Header("Debug")]

    ///Collision
    public void OnTriggerEnter2D(Collider2D collision) {CollisionLogic(collision.gameObject);}

    public void OnCollisionEnter2D(Collision2D collision) {CollisionLogic(collision.gameObject);}

    virtual public void CollisionLogic(GameObject collision)
    {
        DefaultCollision(collision);
    }

    public void DefaultCollision(GameObject collision, string tag = null, string layer = null)
    {
        tag ??= collision.tag;
        layer ??= LayerMask.LayerToName(collision.layer);

        bool slatedForDestroy = false;

        if (layer == "Enemies") 
        {
            pierce--;
        }

        for(int i = 0; i < tagsLayersCollisionNames.Count; i++)
        {
            if (tagsLayersCollisionNames[i] == tag || tagsLayersCollisionNames[i] == layer)
            {
                slatedForDestroy = true;
            }
        }

        if (slatedForDestroy)
        {
            for(int i = 0; i < tagsLayersIgnorCollisionNames.Count; i++)
            {
                if (tagsLayersIgnorCollisionNames[i] == tag || tagsLayersIgnorCollisionNames[i] == layer)
                {
                    slatedForDestroy = false;
                    if (ignoredCollisionsTakePierce) pierce--;
                    break;
                }
            }
        }

        if (pierce < 0 || slatedForDestroy)  {Destroy(gameObject);}
    }
    ///Collision End

    virtual public void Update()
    {
        if (bulletLifetime <= 0) {Destroy(gameObject);}
        else{bulletLifetime -= 1 * Time.deltaTime;}
    }
}
