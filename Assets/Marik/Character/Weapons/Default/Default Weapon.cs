using Unity.VisualScripting;
using UnityEngine;

public class DefaultWeapon : PlayerGunBase
{    
    [SerializeField] GameObject ejectSpawn;
    [SerializeField] GameObject ejectSpawnPoint;
    public override void Fire()
    {
        if (IsFreeToAction(currAmmo, timeTillAction))
        {
            Instantiate(ejectSpawn, ejectSpawnPoint.transform.position, ejectSpawnPoint.transform.rotation);
            if (standeredFireSFX != null) {standeredFireSFX.Play();}
            currAmmo--;
            timeTillAction = standeredAttackCooldown;
            GameObject bullet = Instantiate(bulletPrefab, standeredAttackOutput.transform.position, transform.rotation);
            bullet.GetComponent<Rigidbody2D>().AddForce(GunRotationToVector2().normalized*standeredVelocity, ForceMode2D.Impulse);
            PassStanderedStatsToBullet(bullet);
        }
    }

    void FixedUpdate()
    {
        //FlipWeoponXIfNeeded();
        PointTowardsMouseCurser();
        if (timeTillAction > 0) {timeTillAction--;}
    }

    public override void AltFire() {}

    public override void Reload() {}

    public override void HoldFire(bool Holding)
    {
        if (Holding )Fire();
    }
}
