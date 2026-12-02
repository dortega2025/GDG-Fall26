using UnityEngine;

public class StatIndicatorControl : MonoBehaviour
{
    [Header("Game Objects")]
    [SerializeField] GameObject[] bodyDisplay;
    [SerializeField] GameObject[] gunDisplay;

    [Header("Debug")]
    [SerializeField] StatIndicator[] bodyDisplayS;
    [SerializeField] StatIndicator[] gunDisplayS;

    void Start()
    {
        bodyDisplayS = new StatIndicator[4];
        gunDisplayS = new StatIndicator[4];

        for(int i = 0; i < bodyDisplay.Length; i++)
        {
            bodyDisplayS[i] = bodyDisplay[i].GetComponent<StatIndicator>();
        }
        for(int i = 0; i < gunDisplay.Length; i++)
        {
            gunDisplayS[i] = gunDisplay[i].GetComponent<StatIndicator>();
        }

    }

    public void UpdateBodyDisplay(int health, int defence, int speed, int dash)
    {
        bodyDisplayS[0].UpdateCount(health);
        bodyDisplayS[1].UpdateCount(defence);
        bodyDisplayS[2].UpdateCount(speed);
        bodyDisplayS[3].UpdateCount(dash);
    }

    public void UpdateWeaponDisplay(int damage, int pierce, int ammo, int fireRate)
    {
        gunDisplayS[0].UpdateCount(damage);
        gunDisplayS[1].UpdateCount(pierce);
        gunDisplayS[2].UpdateCount(ammo);
        gunDisplayS[3].UpdateCount(fireRate);
    }

}
