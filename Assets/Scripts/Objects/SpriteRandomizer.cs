using UnityEngine;

public class SpriteRandomizer : MonoBehaviour
{
    private SpriteRenderer objSprite;
    public Sprite[] potentialSprites;

    void Awake()
    {
        objSprite = GetComponent<SpriteRenderer>();
        objSprite.sprite = potentialSprites[Random.Range(0, potentialSprites.Length)];
        Destroy(this);
    }
}
