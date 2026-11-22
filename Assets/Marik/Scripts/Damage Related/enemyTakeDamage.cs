using Unity.VisualScripting;
using UnityEngine;

public class enemyTakeDamage : MonoBehaviour
{
    [SerializeField] private float myHealth;
    [SerializeField] private float defence;
    [SerializeField] private float invinciblityTime;
    [SerializeField] public bool lockDamage;
    [SerializeField] private bool dontDestoryOn0Hp;

    [SerializeField] private bool activateFunction; //Must be attached to same obj as this script
    [SerializeField] private string functionName; //Must not need an argument

    [SerializeField] private bool instantiateOnDestroy;
    [SerializeField] private GameObject prefab;

    [Header("Sounds")]
    [SerializeField] private GameObject deathToon;
    [SerializeField] private GameObject OnHitSound;
    [SerializeField] private GameObject OnInvincibilityHitSound;

    private float timeToVincibility = 0;
    public float damage = -1;
    public float defenceShred = 1;
    public float defenceIgnore = 0;
    public bool ignoreDamage;

    private GameObject player;

    void Start()
    {
        FindPlayer();
    }

    void FixedUpdate(){
        if (timeToVincibility > 0) {timeToVincibility--;}
    }

    public void TakeDamage(float DMG, float DShred = 0, float DIgnore = 0)
    {
        if (ignoreDamage) {return;}
        if (timeToVincibility <= 0)
        {
            if (lockDamage) {myHealth --;}
            else
            {
                DShred++;
                float dIgnoreAdj = defence - DIgnore;
                float dShredAdj = dIgnoreAdj/DShred;
                float finalDef = dShredAdj;
                if (finalDef < 1){finalDef = 1;}

                myHealth -= DMG/finalDef;
            }

            if (OnHitSound != null)
            {
                Instantiate(OnHitSound);
            }

            timeToVincibility = invinciblityTime;

            if (myHealth <= 0)
            {
                if (instantiateOnDestroy)
                {
                    Instantiate(prefab, transform.position, transform.rotation);
                }

                if (activateFunction)
                {
                    gameObject.SendMessage(functionName);
                }

                if (!dontDestoryOn0Hp)
                {
                    Destroy(gameObject);
                }

                if (deathToon != null)
                {
                    Instantiate(deathToon);
                }
            }
        }
        else
        {
            if (OnInvincibilityHitSound != null)
            {
                Instantiate(OnInvincibilityHitSound);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.tag == "PBullet")
        {
            DoDamagePrep(collider.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collider)
    {
        if (collider.gameObject.tag == "PBullet")
        {
            DoDamagePrep(collider.gameObject);
        }
    }

    void DoDamagePrep(GameObject damageSource)
    {
        if (damage == -1)
            {
            P_Bullet_M bulletMDamage = damageSource.GetComponent<P_Bullet_M>();
            BulletsKybrick bulletKDamage = damageSource.gameObject.GetComponent<BulletsKybrick>();
            Bullet Bullet = damageSource.gameObject.GetComponent<Bullet>();
            PlayerBulletBase bulletGen= damageSource.gameObject.GetComponent<PlayerBulletBase>();;
            
            if (bulletGen != null) {damage = bulletGen.damage; defenceShred = bulletGen.DeffenceShred; defenceIgnore = bulletGen.DeffenceIgnore;}
            else if (bulletMDamage != null) {damage = bulletMDamage.damage; defenceShred = bulletMDamage.defenceShred; defenceIgnore = bulletMDamage.defenceIgnore;} 
            //else if (bulletKDamage != null) {damage = PlayerInputKybrick.Atk;}
            else if (Bullet != null) {damage = Bullet.damage;}
            Debug.Log(damage);
        }
        TakeDamage(damage, defenceShred, defenceIgnore);
    }

    private void FindPlayer()
    {
        GameObject[] players;
        players = GameObject.FindGameObjectsWithTag("Player");
        int len = players.Length;
        if (len > 1)
        {
            float closestDistance = -100;
            for(int i = 0; i < len; i++)
            {
                GameObject obj = players[i];
                float dist = Vector3.Distance(obj.transform.position, transform.position);
                if (dist < closestDistance || closestDistance == -100)
                {
                    closestDistance = dist;
                    player = obj;
                }
            }
        }
        else if (len == 1)
        {
            player = players[0];
        }
        else
        {
        }
    }
}
