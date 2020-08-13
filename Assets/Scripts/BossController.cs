using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossController : MonoBehaviour
{
    [Header("Enemy Movement System.")]
    [SerializeField] Vector2[] movementWaypoints;
    [SerializeField] bool canMove = true;
    [SerializeField] float enemyMoveSpeed = 1f;
    [SerializeField] float freezeTime = 1f;
    [SerializeField] float safetyDistance = 1f;
    [SerializeField] float retreatDistance = 1f;

    private Vector2 targetSpot;

    [Header("Enemy Health System.")]
    [SerializeField] float enemyHealth = 1f;

    [Header("Enemy Damage System.")]
    [SerializeField] GameObject enemyProjectilePrefab;
    [SerializeField] Transform targetPlayer;
    [SerializeField] int numberOfProjectiles = 1;
    [SerializeField] int enemyDamage = 1;
    [SerializeField] float enemyAttackSpeed = 1f;
    [SerializeField] float cooldownDuration = 1f;

    private bool insideCamera = false;
    private bool canShoot = true;
    private float cooldownTimer = 0;
    private const string PROJECTILE_PARENT_NAME = "Boss";
    private GameObject projectileParent;
    private Collider2D thisObjectCollider;
    private Camera gameCamera;
    private Plane[] planes;

    [Header("Enemy Rage Mode System.")]
    [SerializeField] float ragePercent = 1f;

    [SerializeField] bool rageMode = false;
    private float enemyHealthRage;

    // General Cached References
    LootDrop lootDrop;

    // Start is called before the first frame update
    void Start()
    {
        targetPlayer = GameObject.FindGameObjectWithTag("Player").transform;
        gameCamera = Camera.main;
        planes = GeometryUtility.CalculateFrustumPlanes(gameCamera);
        thisObjectCollider = GetComponent<Collider2D>();
        lootDrop = FindObjectOfType<LootDrop>();
        GetNextWaypoint();
        DefineBossRageMode();
        CreateProjectileParent();
    }

    private void DefineBossRageMode()
    {
        enemyHealthRage = enemyHealth * ragePercent / 100;
    }

    // Update is called once per frame
    void Update()
    {
        BossMovementAndShooting();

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

    private void CreateProjectileParent()
    {
        projectileParent = GameObject.Find(PROJECTILE_PARENT_NAME);
        if (!projectileParent)
        {
            projectileParent = new GameObject(PROJECTILE_PARENT_NAME);
        }
    }

    private void BossMovementAndShooting()
    {
        if (targetPlayer)
        {
            if (transform.position.x != targetSpot.x && transform.position.y != targetSpot.y && canMove)
            {
                transform.position = Vector2.MoveTowards(transform.position, targetSpot, enemyMoveSpeed * Time.deltaTime);
            }
            else
            {
                GetNextWaypoint();
            }

            if (cooldownTimer <= 0)
            {
                ShootProjectile();
            }
            else
            {
                cooldownTimer -= Time.deltaTime;
            }
        }

        if (enemyHealth <= enemyHealthRage && !rageMode)
        {
            TurnOnRageMode();
        }
    }

    private void TurnOnRageMode()
    {
        rageMode = true;
        enemyMoveSpeed *= 1.3f;
        cooldownDuration *= 0.75f;
        GetComponent<SpriteRenderer>().color = Color.black;
    }

    private void ShootProjectile()
    {
        cooldownTimer = cooldownDuration;
        float angleStep = 360f / numberOfProjectiles;
        float angle = 0f;

        if (insideCamera)
        {
            for (int i = 0; i <= numberOfProjectiles - 1; i++)
            {
                float xPosition = transform.position.x + Mathf.Sin((angle * Mathf.PI) / 180) * 360;
                float yPosition = transform.position.y + Mathf.Cos((angle * Mathf.PI) / 180) * 360;

                Vector2 projectileDirection = new Vector2(xPosition, yPosition);

                GameObject projectile = Instantiate(enemyProjectilePrefab, transform.position, Quaternion.identity) as GameObject;
                projectile.GetComponent<BossProjectileController>().SetDirection(projectileDirection * 3);
                projectile.transform.parent = projectileParent.transform;


                angle += angleStep;
            }
        }
    }

    private void GetNextWaypoint()
    {
        int randomWaypoint = Random.Range(0, movementWaypoints.Length);
        targetSpot = movementWaypoints[randomWaypoint];
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetPlayer.GetComponent<PlayerController>().DamagePlayer(enemyDamage);
        }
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
