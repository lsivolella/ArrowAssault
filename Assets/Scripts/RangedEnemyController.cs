using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangedEnemyController : MonoBehaviour
{
    [Header("Enemy Movement System.")]
    [SerializeField] bool canMove = true;
    [SerializeField] float enemyMoveSpeed = 1f;
    [SerializeField] float freezeTime = 1f;
    [SerializeField] float safetyDistance = 1f;
    [SerializeField] float retreatDistance = 1f;

    [Header("Enemy Health System.")]
    [SerializeField] float enemyHealth = 1f;

    [Header("Enemy Damage System.")]
    [SerializeField] GameObject enemyProjectilePrefab;
    [SerializeField] Transform targetPlayer;
    [SerializeField] int enemyDamage = 1;
    [SerializeField] float cooldownDuration = 1f;

    private bool insideCamera = false;
    private bool canShoot = true;
    private float cooldownTimer = 0;
    private Collider2D thisObjectCollider;
    private Camera gameCamera;
    private Plane[] planes;

    // General Cached References
    LootDrop lootDrop;

    // Start is called before the first frame update
    void Start()
    {
        targetPlayer = GameObject.FindGameObjectWithTag("Player").transform;
        cooldownTimer = cooldownDuration;
        gameCamera = Camera.main;
        planes = GeometryUtility.CalculateFrustumPlanes(gameCamera);
        thisObjectCollider = GetComponent<Collider2D>();
        lootDrop = FindObjectOfType<LootDrop>();
    }

    // Update is called once per frame
    void Update()
    {
        ControllEnemyMovementAndShooting();

        HandleShootingCooldownTime();

        TestEnemyPosition();
    }

    private void TestEnemyPosition()
    {
        if (GeometryUtility.TestPlanesAABB(planes, thisObjectCollider.bounds))
        {
            insideCamera = true;
        }
        else
        {
            insideCamera = false;
        }
    }

    private void HandleShootingCooldownTime()
    {
        if (cooldownTimer <= 0)
        {   
            canShoot = true;
        }
        else
        {
            canShoot = false;
            cooldownTimer -= Time.deltaTime;
        }
    }

    private void ControllEnemyMovementAndShooting()
    {
        if (targetPlayer)
        {
            if (transform.position.y > 4.5)
            {
                Vector2 newPosition = new Vector2(transform.position.x, 4.5f);
                transform.position = Vector2.MoveTowards(transform.position, newPosition, enemyMoveSpeed * Time.deltaTime);
            }
            else if (transform.position.y < -4.5)
            {
                Vector2 newPosition = new Vector2(transform.position.x, -4.5f);
                transform.position = Vector2.MoveTowards(transform.position, newPosition, enemyMoveSpeed * Time.deltaTime);
            }
            else if (transform.position.x > 8.5)
            {
                Vector2 newPosition = new Vector2(8.5f, transform.position.y);
                transform.position = Vector2.MoveTowards(transform.position, newPosition, enemyMoveSpeed * Time.deltaTime);
            }
            else if (transform.position.x < -8.5)
            {
                Vector2 newPosition = new Vector2(-8.5f, transform.position.y);
                transform.position = Vector2.MoveTowards(transform.position, newPosition, enemyMoveSpeed * Time.deltaTime);
            }
            else if (Vector2.Distance(transform.position, targetPlayer.position) > safetyDistance)
            {
                transform.position = Vector2.MoveTowards(transform.position, targetPlayer.position, enemyMoveSpeed * Time.deltaTime);
            }
            else if (Vector2.Distance(transform.position, targetPlayer.position) < safetyDistance && Vector2.Distance(transform.position, targetPlayer.position) > retreatDistance)
            {
                transform.position = this.transform.position;

                if (canShoot && insideCamera)
                {
                    ShootProjectile();
                }
            }
            else if (Vector2.Distance(transform.position, targetPlayer.position) < retreatDistance)
            {
                transform.position = Vector2.MoveTowards(transform.position, targetPlayer.position, -enemyMoveSpeed * Time.deltaTime);
            }
        }
    }

    private void ShootProjectile()
    {
        GameObject newProjectile = Instantiate(enemyProjectilePrefab, transform.position, Quaternion.identity) as GameObject;
        cooldownTimer = cooldownDuration;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetPlayer.GetComponent<PlayerController>().DamagePlayer(enemyDamage);
            StartCoroutine(FreezeMovement());
        }
    }

    IEnumerator FreezeMovement()
    {
        canMove = false;

        yield return new WaitForSeconds(freezeTime);

        canMove = true;
    }

    public void DamageEnemy(float incomingDamage)
    {
        enemyHealth -= incomingDamage;

        if (enemyHealth <= 0)
        {
            Destroy(gameObject);
            lootDrop.GetLootDrop();
        }
    }
}
