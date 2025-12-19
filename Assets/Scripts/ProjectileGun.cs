using System.Collections;
using UnityEngine;

public class ProjectileGun : MonoBehaviour
{
    //bullet
    public GameObject bullet;

    //bullet force
    public float shootForce, upwardForce;

    //gun stats
    public float timeBetweenShooting, spread, range;

    //bool
    public bool readyToShoot;

    //reference
    public Transform attackPoint;
    private GameObject player;
    public GameObject gun;
    private enemyAnimations enemyAnimations;

    private void Awake()
    {
        readyToShoot = false;
        player = GameObject.FindGameObjectWithTag("Player");
        enemyAnimations = GetComponent<enemyAnimations>();
        StartCoroutine(FirstShot());
    }

    private void Update()
    {
        if (readyToShoot && !enemyAnimations.dead)
        {
            Shoot();
            StartCoroutine(ResetShot());
        }
        Vector3 direction = (player.transform.position - attackPoint.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, direction.y, direction.z));
        gun.transform.rotation = lookRotation;
    }

    private void Shoot()
    {
        readyToShoot = false;

        RaycastHit ray;
        Physics.Raycast(attackPoint.position, attackPoint.forward, out ray, range);
        if (ray.collider != null)
        {
            if (ray.collider.transform.parent.gameObject == player)
            {
                Instantiate(bullet, attackPoint.position, Quaternion.identity).transform.GetChild(0).GetComponent<Rigidbody>().AddForce(attackPoint.forward * shootForce, ForceMode.Impulse);
            }
        }
    }

    private IEnumerator ResetShot()
    {
        yield return new WaitForSeconds(timeBetweenShooting);
        readyToShoot = true;
    }

    private IEnumerator FirstShot()
    {
        yield return new WaitForSeconds(Random.Range(0, timeBetweenShooting));
        readyToShoot = true;
    }
}
