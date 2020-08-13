using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    [Header("Projectile Duration System.")]
    [SerializeField] float projectileDuration = 1f;

    [Header("Projectile Damage System.")]
    [SerializeField] float projectileDamage = 1f;

    [Header("Projectile Movement System.")]
    [SerializeField] float projectileSpeed = 1f;

    // Cached References
    BowController bowController;

    // Start is called before the first frame update
    void Start()
    {
        bowController = FindObjectOfType<BowController>();

        Destroy(gameObject, projectileDuration);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * projectileSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var currentProjectileName = bowController.GetCurrentProjectile().name;
        Debug.Log(currentProjectileName);
        Debug.Log("Collision: " + collision);
        if (collision.CompareTag("MeleeEnemy"))
        {
            if (currentProjectileName == "Fire Arrow")
            {
                return;
            }
            else if (currentProjectileName == "Freeze Arrow")
            {
                collision.GetComponent<MeleeEnemyController>().FreezeEnemy();
            }
            collision.GetComponent<MeleeEnemyController>().DamageEnemy(projectileDamage);
            Destroy(gameObject);
        }
        else if (collision.CompareTag("RangedEnemy"))
        {
            Destroy(gameObject);
            collision.GetComponent<RangedEnemyController>().DamageEnemy(projectileDamage);
        }
        else if (collision.CompareTag("Boss"))
        {
            Destroy(gameObject);
            collision.GetComponent<BossController>().DamageEnemy(projectileDamage);
        }
    }
}
