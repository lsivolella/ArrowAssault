using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyProjectileController : MonoBehaviour
{
    [Header("Projectile Damage System.")]
    [SerializeField] int projectileDamage = 1;

    [Header("Projectile Movement System.")]
    [SerializeField] float projectileSpeed = 1f;

    Transform targetPosition;
    Vector2 projectileDirection;


    // Start is called before the first frame update
    void Start()
    {
        targetPosition = GameObject.FindGameObjectWithTag("Player").transform;
        projectileDirection = new Vector2(targetPosition.position.x, targetPosition.position.y);
    }

    // Update is called once per frame
    void Update()
    {
        // The arrow flies to the direction the target was when it was fired.
        transform.position = Vector2.MoveTowards(transform.position, projectileDirection, projectileSpeed * Time.deltaTime);

        // If the arrow gets to the target position it was aiming, it is destroyed.
        if (transform.position.x == projectileDirection.x && transform.position.y == projectileDirection.y)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Destroy(gameObject);
            collision.GetComponent<PlayerController>().DamagePlayer(projectileDamage);
        }
        else
        {
            return;
        }
    }
}
