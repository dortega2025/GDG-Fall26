using System.Collections.Generic;
using Unity.Tutorials.Editor;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerBulletBase : MonoBehaviour
{
    [Header("Affected by Gun")]
    [SerializeField] public float damage;
    [SerializeField] public float DeffenceShred;
    [SerializeField] public float DeffenceIgnore;
    [SerializeField] public int pierce;
    [SerializeField] public float bulletLifetime;

    [Header("What to Collide With")]
    [SerializeField] public List<string> tagsLayersCollisionNames;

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
        if (tag == null) {tag = collision.tag;}
        if (layer == null) {layer = LayerMask.LayerToName(collision.layer);}

        if (layer == "Enemies") {pierce--;}

        for(int i = 0; i < tagsLayersCollisionNames.Count; i++)
        {
            if (tagsLayersCollisionNames[i] == tag || tagsLayersCollisionNames[i] == layer)
            {
                Destroy(gameObject);
            }
        }

        if (pierce < 0)  {Destroy(gameObject);}
    }
    ///Collision End

    virtual public void Update()
    {
        if (bulletLifetime <= 0) {Destroy(gameObject);}
        else{bulletLifetime -= 1 * Time.deltaTime;}
    }
}
