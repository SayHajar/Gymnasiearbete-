using UnityEngine;

public class InventoryInitializer : MonoBehaviour
{
    public InventoryUI inventoryUI;

    private void Start()
    {
        if (inventoryUI == null)
        {
            // Instance sätts i InventoryUI.Awake, så den finns även om panelen stängts i Start
            inventoryUI = InventoryUI.Instance;
        }

        if (inventoryUI == null)
        {
            inventoryUI = FindObjectOfType<InventoryUI>();
        }

        if (inventoryUI != null)
        {
            inventoryUI.SetPlayerTransform(transform);
        }
    }
}
