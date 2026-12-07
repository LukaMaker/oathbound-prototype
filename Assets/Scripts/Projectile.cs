using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float spd, dmg;
    public Unit target;
    private Vector3 aim;
    private void Start()
    {
        AimAt(aim);
    }
    private void FixedUpdate()
    {
        //need to update aim incase target moves
        if (target == null) { Destroy(gameObject); }
        else
        {
            aim = target.transform.position - transform.position;
            if (((target.transform.position - target.transform.position.y * Vector3.up) - (transform.position - transform.position.y * Vector3.up)).magnitude > 2f)
            {
                AimAt(aim);
            }
            aim -= Vector3.up * aim.y;
            if (aim.magnitude != 0) { aim /= aim.magnitude; }

            transform.position += aim * Time.fixedDeltaTime * spd;

            if (((target.transform.position - target.transform.position.y * Vector3.up) - (transform.position - transform.position.y * Vector3.up)).magnitude < 0.2f)
            {
                target.Damage(dmg);
                Destroy(gameObject);
            }
        }
    }

    private void AimAt(Vector3 position)
    {
        float angle = Mathf.Atan2(position.z - transform.position.z, -position.x + transform.position.x) * Mathf.Rad2Deg;
        angle -= 90;
        transform.eulerAngles = new Vector3(transform.eulerAngles.x, angle, transform.eulerAngles.z);
    }
}
