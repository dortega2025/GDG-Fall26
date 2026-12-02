using Unity.VisualScripting;
using UnityEngine;

public class ShellingEject : MonoBehaviour
{
    [Header("Direction")]
    [SerializeField] private float priamaryDirection;
    [SerializeField] private float spread;

    [Header("Power")]
    [SerializeField] private float minPower;
    [SerializeField] private float maxPower;

    [Header("Other")]
    [SerializeField] private int shells; //Set to -1 to auto get max shells
    [SerializeField] private GameObject shell;

    private int spentShells;

    public void SetSpentShells(int shells)
    {
        spentShells = shells;
    }

    void Start()
    {
        GameObject player;
        PlayerGunBase gunBase = null; 

        if(shells < 0)
        {
            player = GameObject.FindWithTag("Player");
            gunBase = player.GetComponentInChildren<PlayerGunBase>();
        }

        if (shells == -1) {shells = gunBase.maxAmmo;}
        shells -= spentShells;

        for(int i = 0; i < shells; i++)
        {
            float power = Random.Range(minPower, maxPower);
            GameObject objShell = Instantiate(shell, transform.position, Quaternion.Euler(0,0,0));
            float direction = UnityEngine.Random.Range(priamaryDirection - spread, priamaryDirection + spread);
            Vector3 V3Dir = Quaternion.Euler(0,0,direction) * Vector3.right;
            objShell.GetComponent<Rigidbody2D>().AddForce(V3Dir.normalized*power, ForceMode2D.Force);
        }
        Destroy(gameObject);
    }
}
