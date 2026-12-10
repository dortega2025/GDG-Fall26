using UnityEngine;

public class GreenFlameChain : MonoBehaviour
{
    [SerializeReference] private Health health;
    [SerializeField] private float Life;
    [SerializeField] private float Speed;
    [SerializeField] private float RotSpeed;
    [SerializeField] private float ChaseDist;
    [SerializeField] private float ChaseMult;

    [SerializeReference] private Rigidbody2D RB;
    [SerializeReference] private GameObject HealthLogic;
    [SerializeReference] public GameObject[] Player;
    private float timer;
    private Vector3 DIR;
    private bool Activatable = true;
    void Start()
    {
        Player = GameObject.FindGameObjectsWithTag("Player");
        HealthLogic = GameObject.Find("HealthLogic");
        health = HealthLogic.GetComponent<Health>();
    }

    // Update is called once per frame
    void Update()
    {
        GameObject player = Player[0];
        timer += Time.deltaTime;
        if (timer >= Life)
        {
            Destroy(gameObject);
        }
        DIR = player.transform.position - transform.position;
        if (Vector2.Distance(transform.position, player.transform.position) >= ChaseDist)
        {
            RB.AddForce(DIR.normalized * Speed * ChaseMult * Time.deltaTime, ForceMode2D.Impulse);
            transform.Rotate(Vector3.forward, RotSpeed*ChaseMult);
        }
        else
        {
            RB.AddForce(DIR.normalized * Speed * Time.deltaTime, ForceMode2D.Impulse);
            transform.Rotate(Vector3.forward, RotSpeed);
        }
        
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject player = Player[0];
        if (collision.gameObject == player)
        {
            Debug.Log("Heya You got hit by chain");
            health.TakeDamage(5);
        }
    }
}
