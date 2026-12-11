using UnityEngine;

public class PuzzleTarget : MonoBehaviour
{
    [Header("Target Identity")]
    public string targetID = "Sun";
    public string projectileTag = "Stone";

    [Header("Visual Feedback")]
    public SpriteRenderer spriteRenderer;
    public Color idleColor = Color.white;
    public Color hitColor = Color.green;

    private FirstBridgePuzzle manager;
    private bool isHit = false;

    public void Init(FirstBridgePuzzle puzzleManager)
    {
        manager = puzzleManager;
        ResetTarget();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHit(collision.gameObject);
    }

    private void HandleHit(GameObject hitObj)
    {
        if (isHit || manager == null) return;
        if (!hitObj.CompareTag(projectileTag)) return;

        isHit = true;
        if (spriteRenderer != null) spriteRenderer.color = hitColor;
        manager.RegisterTargetHit(this);
    }

    public void ResetTarget()
    {
        isHit = false;
        if (spriteRenderer != null) spriteRenderer.color = idleColor;
    }
}