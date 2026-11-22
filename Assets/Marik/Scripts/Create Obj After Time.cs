using UnityEngine;

public class CreateObjAfterTime : MonoBehaviour
{
    [SerializeField] float timeTillSpawn;
    [SerializeField] GameObject[] objsToSpawn;
    [SerializeField] Vector3 relitiveLocation;

    void FixedUpdate()
    {
        if(timeTillSpawn <= 0)
        {
            foreach(GameObject fab in objsToSpawn)
            {
                Instantiate(fab, transform.position + relitiveLocation, transform.rotation);
            }
            Destroy(GetComponent<CreateObjAfterTime>());
        }
        else
        {
            timeTillSpawn--;
        }
    }
}
