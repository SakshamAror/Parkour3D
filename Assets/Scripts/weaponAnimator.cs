using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

public class weaponAnimator : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private float attackRange = 3f;
    [SerializeField] private float attackForce = 10f;
    [SerializeField] private float cooldown = 1f;
    [SerializeField] private float sphereCastRadius = 0.5f;
    [SerializeField] private GameObject crosshairNormal, crosshairAttack;

    [Header("Juice")]
    [SerializeField] private float timeTillHit = 0.1f;
    [SerializeField] private float distanceFromHit = 3f;

    // Time
    private float initialFixedDeltaTime = 0.008f;
    private int noEnemies = 0;
    private float initialTimeScale = 0.1f;
    private int enemiesDead = 0;
    //

    private GameObject player;
    private bool canHit = true;
    void Start()
    {
        anim = GetComponent<Animator>();
        player = transform.parent.parent.parent.gameObject;
        StartCoroutine(UpdateTimeVariables());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetAxis("Fire1") != 0 && canHit)
        {
            anim.enabled = true;
            anim.speed = 1 / Time.timeScale;
            anim.Play("SwordSwing");
            StartCoroutine(Attack());
            StartCoroutine(DisableAnimator());
        }

        if (crosshairNormal != null)
        {
            RaycastHit hit;
            if (Physics.SphereCast(transform.parent.transform.position, sphereCastRadius / 4, transform.parent.transform.forward, out hit, attackRange) && hit.transform.GetComponentInParent<enemyAnimations>() != null)
            {
                if (hit.transform.GetComponentInParent<enemyAnimations>().dead == false)
                {
                    crosshairNormal.SetActive(false);
                    crosshairAttack.SetActive(true);
                }
                else
                {
                    crosshairNormal.SetActive(true);
                    crosshairAttack.SetActive(false);

                }
            }
            else
            {
                crosshairNormal.SetActive(true);
                crosshairAttack.SetActive(false);
            }
        }
    }

    IEnumerator Attack()
    {
        canHit = false;
        RaycastHit hit;
        if (Physics.SphereCast(transform.parent.transform.position, sphereCastRadius, transform.parent.transform.forward, out hit, attackRange))
        {
            Rigidbody rb = hit.transform.GetComponent<Rigidbody>();
            if (rb != null && hit.transform.GetComponentInParent<enemyAnimations>() != null && hit.transform.GetComponentInParent<enemyAnimations>().dead == false)
            {
                // player.transform.LookAt(hit.transform);
                // Smoothly transport the player to just in front of the enemy
                Transform EnemyObj = hit.transform.GetComponentInParent<Animator>().transform;
                Vector3 targetPosition = EnemyObj.position + EnemyObj.forward * distanceFromHit + new Vector3(0, 0.7f, 0);
                StartCoroutine(SmoothTransport(targetPosition));

                yield return new WaitForSeconds(timeTillHit * Time.timeScale);
                rb.AddForce(player.transform.forward * attackForce, ForceMode.Impulse);
                if (hit.transform.CompareTag("Enemy"))
                {
                    enemyAnimations enemyAnim = hit.transform.GetComponentInParent<enemyAnimations>();
                    if (enemyAnim != null)
                    {
                        enemyAnim.dead = true;
                        if (noEnemies == 0)
                        {
                            noEnemies = EnemyObj.parent.childCount;
                        }
                        enemiesDead += 1;
                    }
                    changeTimeScale();
                }
            }
        }

        yield return new WaitForSeconds(cooldown * Time.timeScale);
        canHit = true;
    }

    IEnumerator DisableAnimator()
    {
        yield return new WaitForSeconds(cooldown * Time.timeScale);
        anim.enabled = false;
    }

    IEnumerator SmoothTransport(Vector3 targetPosition)
    {
        float duration = 0.1f * Time.timeScale; // duration of the transport
        Vector3 startPosition = player.transform.position;
        float elapsedTime = 0f;

        // Store the player's velocity before starting the transport
        Vector3 originalVelocity = player.GetComponent<Rigidbody>().linearVelocity;

        // Disable the player's Rigidbody during the transport to prevent interference
        Rigidbody playerRb = player.GetComponent<Rigidbody>();
        playerRb.isKinematic = true;

        while (elapsedTime < duration)
        {
            player.transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        player.transform.position = targetPosition;

        // Re-enable the player's Rigidbody and reapply the original velocity
        playerRb.isKinematic = false;
        playerRb.linearVelocity = originalVelocity;
    }

    private void changeTimeScale()
    {
        Time.timeScale = (float)Math.Round(initialTimeScale + (1 - initialTimeScale) * enemiesDead / noEnemies, 3);
        Time.fixedDeltaTime = initialFixedDeltaTime * Time.timeScale;
    }

    IEnumerator UpdateTimeVariables()
    {
        yield return new WaitForSeconds(0.1f * Time.timeScale);

        initialFixedDeltaTime = Time.fixedDeltaTime / Time.timeScale;
        initialTimeScale = Time.timeScale;
    }

    // IEnumerator Slo-Mo()
    // {
    //     float previousFixedDeltaTime = Time.fixedDeltaTime;
    //     float previousTimeScale = Time.timeScale;

    //     Time.timeScale = previousTimeScale * attackSloMoMult;
    //     Time.fixedDeltaTime = previousFixedDeltaTime * attackSloMoMult;

    //     yield return new WaitForSeconds(sloMoTime);

    //     Time.timeScale = previousTimeScale;
    //     Time.fixedDeltaTime = previousFixedDeltaTime;
    // }
}
