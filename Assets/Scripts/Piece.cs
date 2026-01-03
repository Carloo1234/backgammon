using UnityEngine;

public class Piece : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public float GetHeight()
    {
        return spriteRenderer.bounds.size.y;
    }
}
