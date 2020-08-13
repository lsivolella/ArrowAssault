using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BowPickup : MonoBehaviour
{
    // Cached References
    ChangeBowSprite changeSprite;
    Sprite thisSprite;

    // Start is called before the first frame update
    void Start()
    {
        changeSprite = FindObjectOfType<ChangeBowSprite>();
        thisSprite = GetComponent<SpriteRenderer>().sprite;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Bow picked-up.");
            changeSprite.SwapSprites(thisSprite);
            Debug.Log(thisSprite.name);
            Destroy(gameObject);
        }
        else
        {
            return;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
