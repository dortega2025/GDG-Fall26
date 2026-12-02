using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StatIndicator : MonoBehaviour
{
    [Header("Location")]
    [SerializeField] private float leftMostPoint;
    [SerializeField] private float rightMostPoint;

    [Header("Looks")]
    [SerializeField] private GameObject empty;
    [SerializeField] private List<Sprite> sprites; //Least filled to most filled (Ex. Index0 is yellow, Index4 is red)

    [Header("Other")]
    [SerializeField] public int max;
    [SerializeField] private GameObject holder;

    [SerializeField] private int value = 0;
    private Vector3[] spawns;
    private List<GameObject> spawnedIndicators;

    void Start()
    {
        spawnedIndicators = new List<GameObject>();
        spawns = new Vector3[max];
        float delta = Mathf.Abs(rightMostPoint - leftMostPoint)/(max - 1);
        for(int i = 0; i < max; i++)
        {
            spawns[i] = transform.position;
            spawns[i].x += leftMostPoint + delta*i;
        }
        UpdateCount(value);
    }

    public void UpdateCount(int newVal)
    {
        while(spawnedIndicators.Count >= 1)
        {
            Destroy(spawnedIndicators[0]);
            spawnedIndicators.RemoveAt(0);
        }

        value = newVal;
        for(int i = 0; i < max; i++)
        {
            GameObject spawned = Instantiate(empty, spawns[i], transform.rotation);
            if (holder != null) spawned.transform.SetParent(holder.transform);
            spawnedIndicators.Add(spawned);

            //Set sprite
            if (i < value) 
            {
                if (sprites.Count > i)
                {
                    spawned.GetComponent<SpriteRenderer>().sprite = sprites[i];
                }
                else
                {
                    spawned.GetComponent<SpriteRenderer>().sprite = sprites[sprites.Count - 1];
                }
            }
        }
    }
}
