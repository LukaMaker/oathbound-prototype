using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RapidShot : AttackMethod
{
    public int hitCount = 1;
    public Transform spawn;
    [SerializeField] private int shots;
    [SerializeField] private float projectileSpd;
    [SerializeField] private GameObject projectile;

    public override IEnumerator Attack(Unit self, List<Unit> targets, float speed) //wait 75% then cast
    {
        
        if (isSpecial)
        {
            shots = Mathf.RoundToInt(shots * (1 + 0.1f * self.stats.spScale));
        }
        for (int i = 0; i < shots; i++)
        {
           //animator.Play("Shoot");
            yield return new WaitForSeconds((speed / shots) * 0.3f);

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

            yield return new WaitForSeconds((speed / shots) * 0.7f);
        }
    }
}
