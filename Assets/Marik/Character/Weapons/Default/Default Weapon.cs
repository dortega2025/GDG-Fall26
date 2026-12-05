using UnityEngine;

public class DefaultWeapon : PlayerGunBase
{    
    public override void Fire()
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

    public override void AltFire() {}

    public override void Reload() {}

    public override void HoldFire(bool Holding)
    {
        if (Holding )Fire();
    }
}
