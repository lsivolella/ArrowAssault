using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeEnemyController : MonoBehaviour
{
    [Header("Enemy Movement System.")]
    [SerializeField] bool canMove = true;
    [SerializeField] float enemyMoveSpeed = 1f;
    [SerializeField] float freezeMovementTime = 1f;
    [SerializeField] float freezeEnemyTime = 1f;

    private Color nativeColor;
    private Color freezeColor;

    [Header("Enemy Health System.")]
    [SerializeField] float enemyHealth = 1f;

    [Header("Enemy Damage System.")]
    [SerializeField] Transform targetPlayer;
    [SerializeField] int enemyDamage = 1;

    // General Cached References
    LootDrop lootDrop;

    // Start is called before the first frame update
    void Start()
    {
        targetPlayer = GameObject.FindGameObjectWithTag("Player").transform;
        lootDrop = FindObjectOfType<LootDrop>();
        nativeColor = GetComponent<SpriteRenderer>().color;
        freezeColor = Color.blue;
    }

    // Update is called once per frame
    void Update()
    {
        ControllEnemyMovement();
    }

    private void ControllEnemyMovement()
    {
        if (targetPlayer && canMove)
        {
            transform.position = Vector2.MoveTowards(transform.position, targetPlayer.position, enemyMoveSpeed * Time.deltaTime);
        }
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

        yield return new WaitForSeconds(freezeMovementTime);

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

    public void FreezeEnemy()
    {
        StartCoroutine(FreezeEnemyCoroutine());
    }

    IEnumerator FreezeEnemyCoroutine()
    {
        GetComponent<Animator>().enabled = false;
        GetComponent<SpriteRenderer>().color = freezeColor;
        canMove = false;
        yield return new WaitForSeconds(freezeEnemyTime);
        GetComponent<Animator>().enabled = true;
        canMove = true;
        GetComponent<SpriteRenderer>().color = nativeColor;
    }
}
