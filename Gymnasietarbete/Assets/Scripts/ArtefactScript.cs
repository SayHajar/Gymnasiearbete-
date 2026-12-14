using UnityEngine;

public class ArtefactScript : MonoBehaviour
{
    [Header("Artefact Item")]
    public ItemDefinition goldenIdolItem;
    public GameObject idolVisualOnPedestal;

    [Header("Escape Manager")]
    public TempleEscapeManager escapeManager;

    private bool taken = false;

    private void OnCollisionEnter2D(Collider2D other)
    {
        if (taken || !other.CompareTag("Player")) return;

        taken = true;

        // Add Idol to player's inventory
        Inventory inv = other.GetComponentInChildren<Inventory>();
        if (inv == null && InventoryUI.Instance != null)
        {
            inv = InventoryUI.Instance.inventory;
        }

        if (inv != null && goldenIdolItem != null)
        {
            inv.AddItem(goldenIdolItem, 1);
        }

        if (idolVisualOnPedestal != null)
        {
            idolVisualOnPedestal.SetActive(false);
        }

        if (escapeManager != null)
        {
            escapeManager.StartEscapeSequence();
        }
    }
}