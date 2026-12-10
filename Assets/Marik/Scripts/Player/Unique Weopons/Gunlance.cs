using UnityEngine;
using UnityEngine.InputSystem;


public class Gunlance : PlayerGunBase
{
    [Header("GL Settings")]
    [SerializeField] public float timeToPauseMovementAfterStdFire;
    [SerializeField] public float timeToPauseMovementAltStdFire;
    [SerializeField] public float timeToPauseMovementAfterReload;
    [SerializeField] public float standeredFireRecoil;
    [SerializeField] public float altFireRecoil;

    [Header("More No Touch")]
    public Rigidbody2D playerBod;
    public string lastAction = null;
    public GameObject reloadAni;

    void Start()
    {
        playerBod = transform.parent.GetComponent<Rigidbody2D>();
    }

    public float timeTillUnpauseMovement = 0;
    void FixedUpdate()
    {
        GenUpdate();
        FlipWeoponXIfNeeded();
        
        if (timeTillUnpauseMovement > 0)
        {
            timeTillUnpauseMovement--;

            if (lastAction == "Reload" && reloadAni != null)
            {
                int dir = -1; if (parentControl.IsPlayerFacingRight()) {dir = 1;}
                reloadAni.transform.position = transform.position + new Vector3(dir, 1, 0);
            }
        }
        else if (parentControl.GetMovementPauseState())
        {
            parentControl.UnpauseMovement();
        }
        else
        {
            if (sprRen.sprite == null)
            {
                sprRen.sprite = defaultGunSprite;
            }
        }
    }

    public override void Fire()
    {
        if (IsFreeToAction(currAmmo, timeTillAction))
        {
            currAmmo--;
            timeTillAction = standeredAttackCooldown;
            CreateShelling();

            timeTillUnpauseMovement = timeToPauseMovementAfterStdFire;
            parentControl.InintMovePause();
            playerBod.AddForce(GunRotationToVector2(0, 180)*standeredFireRecoil, ForceMode2D.Impulse); 
            lastAction = "Fire";
        }
    }
    private void CreateShelling()
    {
        GameObject shellingObj = Instantiate(bulletPrefab, standeredAttackOutput.transform.position, transform.rotation);
        PassStanderedStatsToBullet(shellingObj);
        standeredFireSFX.Play();
    }
    public override void AltFire()
    {
        
    }
    public override void Reload()
    {
        if (IsFreeToAction(5, timeTillAction) && parentControl.IsGoundedPub())
        {
            int dir = -1;
            if (parentControl.IsPlayerFacingRight())
            {
                dir = 1;
            }
            currAmmo = maxAmmo;
            reloadAni = Instantiate(reloadAnimation, transform.position + new Vector3(dir, 1, 0), Quaternion.Euler(0,0,0));
            reloadAni.GetComponent<SpriteRenderer>().flipX = !parentControl.IsPlayerFacingRight();
            timeTillUnpauseMovement = timeToPauseMovementAfterReload;
            parentControl.InintMovePause();
            sprRen.sprite = null;
            lastAction = "Reload";
            standeredReloadSFX.Play();
            timeTillAction = timeToPauseMovementAfterReload;
        }
    }

    public override void HoldFire(bool Holding) {}

}
