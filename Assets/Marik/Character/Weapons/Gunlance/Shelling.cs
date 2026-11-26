using UnityEngine;


public class NormalShelling : PlayerBulletBase
{
    [Header("Shelling Options")]
    [SerializeField] public float explotionPartDelay;
    [SerializeField] public GameObject[] explotionLocations;
    [SerializeField] public GameObject explotion;

    [Header("Debug")]
    [SerializeField] public float time = 0;
    [SerializeField] public int index = 0;
    void FixedUpdate()
    {
        time--;
        if (time <= 0 && index < explotionLocations.Length)
        {
            time = explotionPartDelay;
            Instantiate(explotion, explotionLocations[index].transform.position, explotionLocations[index].transform.rotation);
            index++;
        }
        else if (!(index < explotionLocations.Length))
        {
            Destroy(gameObject);
        }
    }

    override public void CollisionLogic(GameObject collision) {}
    public override void Update() {}

}
