using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerVisual : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private const string IS_RUNNING = "IsRunning";

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        Vector2 inputVector = GameInput.Instance.GetMovementVector();

        animator.SetBool(IS_RUNNING, Player.Instance.IsRunning());

        if (inputVector.x > 0.01f)
            spriteRenderer.flipX = false;
        else if (inputVector.x < -0.01f)
            spriteRenderer.flipX = true;
    }
}
