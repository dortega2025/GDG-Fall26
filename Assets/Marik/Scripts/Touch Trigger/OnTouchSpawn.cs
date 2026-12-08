using System;
using UnityEngine;

public class OnTouchSpawn : MonoBehaviour
{
    [SerializeField] GameObject[] objToSpawns;
    [SerializeField] Vector3 relitiveSpawnLocation;
    [SerializeField] string prefabName;
    private bool spawned = false;

    private void OnTriggerEnter2D(Collider2D Collider2D)
    {
        if (Collider2D.gameObject.tag == "Player")
        {
            if (prefabName == "")
            {
                for (int i = 0; i < objToSpawns.Length; i++)
                {
                    Instantiate(objToSpawns[i], relitiveSpawnLocation + transform.position, transform.rotation);
                }
                spawned = true;
            }
            else
            {
                Instantiate(Resources.Load<GameObject>(prefabName), relitiveSpawnLocation + transform.position, transform.rotation);
            }
        }   
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (spawned) Destroy(gameObject);
    }
}