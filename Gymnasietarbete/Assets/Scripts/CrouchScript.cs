using UnityEngine;

public class CrouchScript : MonoBehaviour
{
    [Header("Bas")]
    [SerializeField] private float crouchHeightMultiplier = 0.5f;
    [SerializeField] private CapsuleCollider2D col;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Förbättrad crouch (aktiveras bara i scen 0)")]
    public bool enhancedCrouch = false;
    [SerializeField] private LayerMask ceilingLayer = 64; // lager 6 = Ground

    private Vector2 originalColliderSize;
    private Vector2 originalColliderOffset;
    private Vector3 originalPlayerScale;
    private Vector2 originalSpriteSize;

    public bool isCrouching = false;

    private void Start()
    {
        if (col == null)
            col = GetComponent<CapsuleCollider2D>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (col != null)
        {
            originalColliderSize = col.size;
            originalColliderOffset = col.offset;
        }

        originalPlayerScale = transform.localScale;

        if (spriteRenderer != null)
            originalSpriteSize = spriteRenderer.size;
    }

    private void Update()
    {
        if (!enhancedCrouch)
        {
            if (Input.GetKeyDown(KeyCode.LeftControl))
                Crouch();
            else if (Input.GetKeyUp(KeyCode.LeftControl))
                StandUp();

            return;
        }

        // Håll inne Ctrl för att croucha. Res dig bara när det finns plats ovanför.
        if (Input.GetKey(KeyCode.LeftControl))
        {
            Crouch();
        }
        else if (isCrouching)
        {
            StandUp();
        }
    }

    private void Crouch()
    {
        if (isCrouching) return;
        isCrouching = true;

        if (col != null)
        {
            float newHeight = originalColliderSize.y * crouchHeightMultiplier;
            col.size = new Vector2(originalColliderSize.x, newHeight);

            float heightDelta = originalColliderSize.y - newHeight;
            col.offset = new Vector2(originalColliderOffset.x, originalColliderOffset.y - (heightDelta / 2f));
        }

        // I förbättrat läge byter PlayerAnimator sprite istället - vi skalar inte spelaren
        if (enhancedCrouch) return;

        if (spriteRenderer != null && spriteRenderer.drawMode != SpriteDrawMode.Simple)
        {
            spriteRenderer.size = new Vector2(originalSpriteSize.x, originalSpriteSize.y * crouchHeightMultiplier);
        }
        else
        {
            transform.localScale = new Vector3(
                originalPlayerScale.x,
                originalPlayerScale.y * crouchHeightMultiplier,
                originalPlayerScale.z
            );
        }
    }

    private void StandUp()
    {
        if (!isCrouching) return;

        if (enhancedCrouch && !CanStandUp())
            return;

        ForceStandUp();
    }

    /// <summary>Reser spelaren direkt, även om det inte finns plats ovanför (t.ex. vid respawn).</summary>
    public void ForceStandUp()
    {
        if (!isCrouching) return;

        isCrouching = false;

        if (col != null)
        {
            col.size = originalColliderSize;
            col.offset = originalColliderOffset;
        }

        if (enhancedCrouch) return;

        if (spriteRenderer != null && spriteRenderer.drawMode != SpriteDrawMode.Simple)
        {
            spriteRenderer.size = originalSpriteSize;
        }
        else
        {
            transform.localScale = originalPlayerScale;
        }
    }

    /// <summary>Kontrollerar om det finns plats att resa sig (inget i vägen ovanför huvudet).</summary>
    private bool CanStandUp()
    {
        if (col == null) return true;

        float scaleY = Mathf.Abs(transform.lossyScale.y);
        float extraHeight = (originalColliderSize.y - col.size.y) * scaleY;
        if (extraHeight <= 0.001f) return true;

        Bounds bounds = col.bounds;
        Vector2 center = new Vector2(bounds.center.x, bounds.max.y + extraHeight * 0.5f);
        Vector2 size = new Vector2(bounds.size.x * 0.9f, extraHeight * 0.9f);

        return Physics2D.OverlapBox(center, size, 0f, ceilingLayer) == null;
    }
}
