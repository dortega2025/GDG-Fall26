using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnterTrigger : MonoBehaviour
{

    [SerializeReference] private GameObject ActivateThis;
    public GameObject[] CheckFor;
        public bool entered;
    void Start()
    {
        CheckFor = GameObject.FindGameObjectsWithTag("Player");
        ActivateThis.SetActive(false);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(CheckFor.Contains<GameObject>(collision.gameObject))
        {
            entered = true;
            ActivateThis.SetActive(true);
        }
    }
   
}
