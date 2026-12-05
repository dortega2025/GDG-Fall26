using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class Health : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] public float currentHealth;
    [SerializeField] public float maxHealth;
    [SerializeField] public float InvulTime;
    [SerializeField] public float InvulTimeMax;
    [SerializeField] public float Def;

    [Header("Stats")]
    [SerializeField] private float timeTillTransition;
    [SerializeField] private GameObject transIn;
    private bool deathLoad;

    public HealthBar healthBar;
    private Canvas UIObject;

    void Start()
    {
        UIObject = FindAnyObjectByType<Canvas>();
    }

    public void UpdateHeathCap()
    {
      currentHealth = maxHealth; 
      healthBar.SetMaxHealth(maxHealth); 
    }



    public void TakeDamage(float damage)
    {
        if (InvulTime <= 0)
        {
            InvulTime = InvulTimeMax;

            currentHealth -= damage/Def;

            healthBar.SetHealth(currentHealth);
        }
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        if (currentHealth <= 0 && !deathLoad)
        {
            InitiateDeath();
            
        }
    }

    public float GetHealth()
    {
        return currentHealth;
    }

    public void InitiateDeath()
    {
        deathLoad = true;
        GameObject obj = Instantiate(transIn, UIObject.transform);
        obj.transform.position = UIObject.transform.position;
        GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
    }

    public void Update()
    {
        if (InvulTime - Time.deltaTime >= 0)
        {
            InvulTime -= Time.deltaTime;
        }
        else
        {
            InvulTime = 0;
        }
    }

    void FixedUpdate()
    {
        if (deathLoad)
        {
            timeTillTransition--;
            if (timeTillTransition <= 0)
            {
                SceneManager.LoadScene("Death Scene");
            }     
        }
    }

}
