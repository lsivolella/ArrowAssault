using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Player Movement System.")]
    [SerializeField] Animator playerAnimator;
    [SerializeField] float playerMoveSpeed = 1f;

    private bool facingRight = true;
    private Rigidbody2D playerRigidbody;
    private Vector2 movementDirection;

    [Header("Player Health System.")]
    [SerializeField] Image[] hearts;
    [SerializeField] Sprite fullHeart;
    [SerializeField] Sprite emptyHeart;
    [SerializeField] int playerMaxHealth = 1;
    [SerializeField] float playerRecoveryTime = 1f;

    private Color nativeColor;
    private bool inRecovery;
    private float recoveryCounter = 0f;
    private int playerCurrentHealth;

    [Header("Player Damage System")]
    private BowController bowController;

    [Header("Others")]
    [SerializeField] LevelManager levelManager;


    // Start is called before the first frame update
    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
        bowController = FindObjectOfType<BowController>();
        nativeColor = GetComponent<SpriteRenderer>().color;

        playerCurrentHealth = playerMaxHealth;

    }

    // Update is called once per frame
    void Update()
    {
        MovementDetection();

        FireDetection();

        SetRecoveryTime();
    }

    private void SetRecoveryTime()
    {
        if (inRecovery)
        {
            GetComponent<SpriteRenderer>().color = Color.green;

            recoveryCounter += Time.deltaTime;

            if (recoveryCounter >= playerRecoveryTime)
            {
                inRecovery = false;
                recoveryCounter = 0;
                GetComponent<SpriteRenderer>().color = nativeColor;
            }
        }
    }

    private void FireDetection()
    {
        if (Input.GetButton("Fire1"))
        {
            bowController.ShotProjectile();
        }
    }

    public void MovementDetection()
    {
        movementDirection.x = Input.GetAxisRaw("Horizontal");
        movementDirection.y = Input.GetAxisRaw("Vertical");

        //Vector2 playerPosition = playerRigidbody.position;

        if (Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0)
        {
            playerAnimator.SetBool("isMoving", true);
        }
        else
        {
            playerAnimator.SetBool("isMoving", false);
        }

        Vector2 dir = Input.mousePosition - Camera.main.WorldToScreenPoint(transform.position);

        if (dir.x > 0 && !facingRight || dir.x < 0 && facingRight)
        {
            FlipPlayerSprite();
        }

    }

    private void FlipPlayerSprite()
    {
        facingRight = !facingRight;
        transform.Rotate(0f, 180f, 0f);
    }

    private void FixedUpdate()
    {
        playerRigidbody.MovePosition(playerRigidbody.position + (movementDirection * playerMoveSpeed * Time.fixedDeltaTime));
    }

    public void DamagePlayer(int incomingDamage)
    {
        if (!inRecovery)
        {
            inRecovery = true;
            playerCurrentHealth -= incomingDamage;
            UpdateHealthUI(playerCurrentHealth);

            if (playerCurrentHealth <= 0)
            {   
                Destroy(gameObject);
                levelManager.GameOver();
            }
        }
    }

    public void UpdateHealthUI(int playerCurrentHealth)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < playerCurrentHealth)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    }

    public void RecoverHealth(int healthRecover)
    {
        if (playerCurrentHealth >= playerMaxHealth)
        {
            return;
        }
        else
        {
            playerCurrentHealth += healthRecover;
            UpdateHealthUI(playerCurrentHealth);
        }
    }


    // Code for pausing the game from: https://answers.unity.com/questions/728949/difference-between-inputgetaxis-and-getaxisraw.html#:~:text=2%20Replies&text=Yes%20%2D%20your%20understanding%20is%20correct,a%20keyboard%20or%20joystick%20button).
    /*
        if (Input.GetAxisRaw ("Pause")> 0) 
        { 
            if (Inp == 0) 
                { if (Pause == false) 
                    { 
                        Pause = true; 
                    } 
                    else 
                    { 
                        Pause = false; 
                    } 
                } 
            Inp = 1;
        } Else { Inp = 0; } Debug.log (InP);

        if (Pause) {

        Time.timeScale = 0; ObjCanvasPause.SetActive (true); // Inp = 0; } Else {
        ObjCanvasPause.SetActive (false); Time.timeScale = 1; }
        */
}
