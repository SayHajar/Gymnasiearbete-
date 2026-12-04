using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SignItemGiver : MonoBehaviour
{
    [Header("Sign Dialogue")]
    [TextArea(2, 5)]
    public string signMessage = "Simon says: 'Take these jugs, A five-gallon and a three-gallon. Fill one of the jugs with exact four gallons of water.'";
    public TextMeshProUGUI signTextDisplay;
    public GameObject signPanel;

    [Header("Items Granted When Read")]
    public List<ItemDefinition> itemsToGive = new();
    public bool giveAutomaticallyOnWalkPast = true;
    public KeyCode interactKey = KeyCode.F;

    private bool playerInRange = false;
    private bool hasGivenItems = false;
    private Inventory playerInventory;

    private void Update()
    {
        if (!giveAutomaticallyOnWalkPast && playerInRange && Input.GetKeyDown(interactKey))
        {
            ReadSign();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = true;
        playerInventory = other.GetComponentInChildren<Inventory>();
        if (playerInventory == null && InventoryUI.Instance != null)
        {
            playerInventory = InventoryUI.Instance.inventory;
        }

        if (giveAutomaticallyOnWalkPast)
        {
            ReadSign();
        }
        else if (signTextDisplay != null)
        {
            if (signPanel != null) signPanel.SetActive(true);
            signTextDisplay.text = $"Press [{interactKey}] to read sign";
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;
        if (signPanel != null) signPanel.SetActive(false);
    }

    private void ReadSign()
    {
        if (signPanel != null) signPanel.SetActive(true);
        if (signTextDisplay != null) signTextDisplay.text = signMessage;

        if (!hasGivenItems && playerInventory != null)
        {
            foreach (var item in itemsToGive)
            {
                if (item != null)
                {
                    playerInventory.AddItem(item, 1);
                }
            }
            hasGivenItems = true;
        }
    }
}