using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerGunBase : MonoBehaviour
{
    //Important!!
    //Gun should point upwards at default

    //Guide: https://docs.google.com/document/d/1phKQT8YC70EpQBkctQ7btM0lRPukaOGIJX_25H9u4Lw/edit?usp=sharing
    [SerializeField] public bool isPreview;

    [Header("General Damage")]
    [SerializeField] public float standeredAttackDamage;
    [SerializeField] public float standeredDefenceShred;
    [SerializeField] public float standeredDefenceIgnore;

    [Header("General")]
    [SerializeField] public int maxAmmo; // 0 or less means infite ammo, it is autoamicaly set to -10, which represent infinite ammo. 
    [SerializeField] public float standeredBulletLifetime;
    [SerializeField] public float standeredBulletSpread;
    [SerializeField] public float standeredAttackCooldown;
    [SerializeField] public int standeredPierce; //0 pierce means its first collision destroy's the bullet
    [SerializeField] public float standeredVelocity;
    [SerializeField] public GameObject bulletPrefab;
    [SerializeField] public GameObject weoponObj;

    [Header("General Reload")]
    [SerializeField] public GameObject reloadAnimation;
    [SerializeField] public GameObject ammoUIPrefab;
    [SerializeField] public Vector3 UiSpawnLoc;
    [Header("No Touch")]
    public Canvas UIObject;
    public GameObject ammoUI;

    [Header("General Positioning")]
    [SerializeField] public GameObject standeredAttackOutput;

    [Header("General Sound")]
    [SerializeField] public AudioSource standeredFireSFX;
    [SerializeField] public AudioSource standeredaltFireSFX;
    [SerializeField] public AudioSource standeredReloadSFX;

    [Header("Adjustments")]
    public float joyStickSensitivity;

    [Header("Extra")]
    public bool APITP;

    [Header("No Touch")]
    public int currAmmo;
    public float timeTillAction = 0;
    public float adjAngle;
    public SpriteRenderer sprRen;
    public PlayerBase parentControl;
    public Sprite defaultGunSprite;
    public GameObject player;
    
    //
    public bool aimingByMouseCursor = true;

    public Camera camera;

    void Awake()
    {
        if (maxAmmo <= 0) maxAmmo = -10;

        player = GameObject.FindGameObjectWithTag("Player");
        parentControl = transform.GetComponentInParent<PlayerBase>();
        sprRen = weoponObj.GetComponent<SpriteRenderer>();
        defaultGunSprite = sprRen.sprite;
        currAmmo = maxAmmo;
        camera = Camera.main;

        if (!isPreview)
        {
            GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerBase>().SetWeapon(gameObject);
            UIObject = FindAnyObjectByType<Canvas>();
            if (ammoUIPrefab != null)
            {
                PrepairAmmoUI();
            }
        }

        //Temp
        if (APITP)
        {
            PlayerInput i = player.AddComponent<PlayerInput>();
            i.Atk = standeredAttackDamage;
        }

    }

    void FixedUpdate()
    {
        GenUpdate();
    }

    public void AimWeapon()
    {
        if (Vector2.Distance(Mouse.current.delta.ReadValue(), Vector2.zero) > 1)
        {
            aimingByMouseCursor = true;
        } 
        
        if (aimingByMouseCursor) PointTowardsMouseCurser();
        else PointTowardsRightStick();
    }

    public void PointTowardsMouseCurser(float offset = 0)
    {
        Vector3 mousePos = new Vector3(Mouse.current.position.x.ReadValue(), Mouse.current.position.y.ReadValue(), 0f);
        mousePos = camera.ScreenToWorldPoint(mousePos);
        Vector3 direction = mousePos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90;
        angle = Mathf.Repeat(angle, 360);
        angle -= transform.rotation.z;
        transform.eulerAngles = new Vector3(0, 0, angle + offset);
    }
    public void PointTowardsRightStick()
    {
        Vector2 dir = parentControl.GetRightJoystickVector();
        if (Vector2.Distance(dir, Vector2.zero) > joyStickSensitivity)
        {
            Vector2 direction = dir;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90;
            angle = Mathf.Repeat(angle, 360);
            angle -= transform.rotation.z;
            transform.eulerAngles = new Vector3(0, 0, angle);
        }
    }

    public bool IsFreeToAction(int ammo, float time)
    {
        return (ammo >= 1 || ammo <= -10) && time <= 1;
    }

    public void GenUpdate()
    {
        AimWeapon();
        if (timeTillAction > 0) {timeTillAction--;}
    }

    public void PassStanderedStatsToBullet(GameObject bullet)
    {
        PlayerBulletBase bulletTypeD = bullet.GetComponent<PlayerBulletBase>();
        if (bulletTypeD != null)
        {
            bulletTypeD.damage = standeredAttackDamage;
            bulletTypeD.defenceShred = standeredDefenceShred;
            bulletTypeD.defenceIgnore = standeredDefenceIgnore;
            bulletTypeD.pierce = standeredPierce;
            bulletTypeD.bulletLifetime = standeredBulletLifetime;
            return;
        }
    }

    public Vector2 GunRotationToVector2(float spread = 0, float degreeOffset = 0)
    {
        Vector3 r1 = transform.rotation * Quaternion.Euler(0, 0, 90 + degreeOffset) * Quaternion.Euler(0, 0, UnityEngine.Random.Range(-spread, spread)) * Vector3.right;
        quaternion q1 = Quaternion.Euler(r1);
        return new Vector2(r1.x, r1.y);
    }
    
    public void FlipWeoponXIfNeeded(float offset = 0)
    {
        adjAngle = transform.eulerAngles.z + 180 + offset;
        if (adjAngle > 360 &&  adjAngle < 538)
        {
            sprRen.flipX = false;
        }
        else
        {
            sprRen.flipX = true;
        }
    }
    
    public void PrepairAmmoUI(bool autoUpdate = true)
    {
        ammoUI = Instantiate(ammoUIPrefab, UIObject.transform);
        ammoUI.GetComponent<ShellingsAmmoCount>().refrenceScript = GetComponent<PlayerGunBase>();
        ammoUI.GetComponent<ShellingsAmmoCount>().doAutoUpdate = autoUpdate;
    }
    //Placeholder
    public virtual void Fire()
    {
        if (IsFreeToAction(currAmmo, timeTillAction))
        {
            if (standeredFireSFX != null) {standeredFireSFX.Play();}

            currAmmo--;
            timeTillAction = standeredAttackCooldown;
            GameObject bullet = Instantiate(bulletPrefab, standeredAttackOutput.transform.position, transform.rotation);
            bullet.GetComponent<Rigidbody2D>().AddForce(GunRotationToVector2().normalized*standeredVelocity, ForceMode2D.Impulse);
            PassStanderedStatsToBullet(bullet);
        }
    }

    public virtual void AltFire() {}

    public virtual void Reload() {}

    public virtual void HoldFire(bool Holding){}

}
