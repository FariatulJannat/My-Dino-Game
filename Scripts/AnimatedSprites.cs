using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatedSprite : MonoBehaviour
{
    public Sprite[] sprites;
    private SpriteRenderer spriteRenderer;
    private int frame;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
            Debug.LogError("AnimatedSprite requires a SpriteRenderer component.");
    }

    private void OnEnable()
    {
        if (sprites == null || sprites.Length == 0 || spriteRenderer == null)
            return;

        frame = 0;
        spriteRenderer.sprite = sprites[frame];
        Invoke(nameof(Animate), 1f / Mathf.Max(GameManager.Instance != null ? GameManager.Instance.gameSpeed : 1f, 0.01f));
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    private void Animate()
    {
        if (spriteRenderer == null || sprites == null || sprites.Length == 0)
            return;

        frame++;

        if (frame >= sprites.Length)
        {
            frame = 0;
        }

        spriteRenderer.sprite = sprites[frame];
        float speed = GameManager.Instance != null ? Mathf.Max(GameManager.Instance.gameSpeed, 0.01f) : 1f;
        Invoke(nameof(Animate), 1f / speed);
    }
} 