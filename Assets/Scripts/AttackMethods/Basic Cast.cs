using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicCast : AttackMethod
{
    public int hitCount = 1;
    public Transform spawn;
    [SerializeField] private float projectileSpd;
    [SerializeField] private GameObject projectile;
    public override IEnumerator Attack(Unit self, List<Unit> targets, float speed) //wait 75% then cast
    {
        
        yield return new WaitForSeconds(speed * 0.8f);

        transform.eulerAngles -= Vector3.up * 25;
        int count = hitCount;
        foreach (Unit target in targets)
        {
            if (target) //from list of targets attacks the first one
            {
                GameObject curProjectile = Instantiate(projectile, spawn.position, Quaternion.identity);
                curProjectile.GetComponent<Projectile>().dmg = self.stats.attackDamage;
                curProjectile.GetComponent<Projectile>().spd = projectileSpd;
                curProjectile.GetComponent<Projectile>().target = target;
                count--;
                if (count == 0)
                {
                    break;
                }
            }
        }

        yield return new WaitForSeconds(speed * 0.2f);
    }
}
