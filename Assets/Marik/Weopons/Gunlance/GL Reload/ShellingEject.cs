using Unity.VisualScripting;
using UnityEngine;

public class ShellingEject : MonoBehaviour
{
    [SerializeField] private float power;
    [SerializeField] private float shells;
    [SerializeField] private GameObject shell;

    void Start()
    {
        for(int i = 0; i < shells; i++)
        {
            GameObject objShell = Instantiate(shell, transform.position, Quaternion.Euler(0,0,0));
            float direction = UnityEngine.Random.Range(-45, 45) + 90;
            Vector3 V3Dir = Quaternion.Euler(0,0,direction) * Vector3.right;
            objShell.GetComponent<Rigidbody2D>().AddForce(V3Dir.normalized*power, ForceMode2D.Force);
        }
        Destroy(gameObject);
    }

}
