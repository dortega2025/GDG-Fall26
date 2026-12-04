using UnityEngine;

public class RocketLanceK : PlayerGunBase
{
    [SerializeReference] public GameObject Lance;
    public GameObject Pivot;
    public Sprite Base;
    public Sprite Launch;
    public GameObject Player;
    public PlayerBase PB;
    public float AtkRange;
    public float AtkSpd = 1;
    public float HoldTimer = 2;
    public float Recharge;
    public float HoldTime;
    public float RechargeTime;
    public float AtkTime;
    public float LaunchPower;
    public float ChargeBonus;
    public bool Returning; 
    public bool Held;
    public bool Launching=false;
    private Vector2 LastMousePos;
    private Vector2 LastVel;


    public void Update()
    {
        if (Launching)
        {
            RocketLaunch();
        }
        else
        {
            if (AtkTime > 0)
            {
                AtkTime -= Time.deltaTime;
            }
            else
            {
                AtkTime = 0;
            }
        }
    }
    public override void Fire()
    {
        Rigidbody2D RB = Lance.GetComponent<Rigidbody2D>();
        if (!Returning&&AtkTime<=0&&!Held)
        {
            RB.AddForce(GunRotationToVector2().normalized * standeredVelocity, ForceMode2D.Impulse);
            if (Vector2.Distance(Pivot.transform.position, Lance.transform.position) >= AtkRange)
            {
                Returning = true;
            }
        }
        else
        {
            Lance.transform.position = Vector2.MoveTowards(Lance.transform.position, Pivot.transform.position, standeredVelocity);
            if(Vector2.Distance(Pivot.transform.position, Lance.transform.position) <= 0.25F)
            {
                Lance.transform.position = Pivot.transform.position;
                Lance.transform.rotation = Pivot.transform.rotation;
                Returning = false;
                AtkTime = AtkSpd;
            }
        }
        if (Held)
        {
            HoldTime += Time.deltaTime;
            if (HoldTime >= HoldTimer)
            {
                Launching = true;
                Held = false;
                HoldTime = 0;
                LastMousePos = GunRotationToVector2().normalized;
                Rigidbody2D TB = Player.GetComponent<Rigidbody2D>();
                LastVel = TB.linearVelocity;
            }
        }
        else
        {
            HoldTime = 0;
        }
    }

    public override void AltFire() { }

    public override void Reload() { }

    public override void HoldFire(bool Holding) 
    {
        if (!Launching)
        {
            Held = Holding;
            Debug.Log(Held);
        }
    }
    public void RocketLaunch()
    {
        float CurrentLaunch;
        if (HoldTime == 0)
        {
            CurrentLaunch = LaunchPower * ChargeBonus;
        }
        else
        {
            CurrentLaunch = (LaunchPower * HoldTime) * ChargeBonus;
        }
        Rigidbody2D RB = Player.GetComponent<Rigidbody2D>();
        RB.AddForce(LastMousePos * CurrentLaunch, ForceMode2D.Impulse);
        RB.linearVelocity = new Vector2(RB.linearVelocityX+ (Time.deltaTime * ChargeBonus), RB.linearVelocityY + (Time.deltaTime * ChargeBonus));
        RechargeTime += Time.deltaTime;
        if (RechargeTime >= 0.5)
        {
            Launching = false;
            
        }
    }
}
