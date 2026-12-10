using UnityEngine;

public class EmptyEAttack : MonoBehaviour
{
    [SerializeReference] private Health health;
    [SerializeReference] private GameObject HealthLogic;
    [SerializeReference] private GameObject[] Player;
    [SerializeField] private float Dmg;
    void Start()
    {
        Player = GameObject.FindGameObjectsWithTag("Player");
        HealthLogic = GameObject.Find("HealthLogic");
        health = HealthLogic.GetComponent<Health>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject player = Player[0];
        if (collision.gameObject == player)
        {
            health.TakeDamage(Dmg);
            Destroy(gameObject);
        }
    }

}