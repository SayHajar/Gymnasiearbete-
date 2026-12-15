using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private static InventoryUI instance;

    /// <summary>
    /// Panelen kan vara avstängd i scenen (stängd från start), så vi letar även bland
    /// inaktiva objekt när ingen instans finns ännu.
    /// </summary>
    public static InventoryUI Instance
    {
        get
        {
            if (instance == null)
                instance = FindFirstObjectByType<InventoryUI>(FindObjectsInactive.Include);

            return instance;
        }
        private set => instance = value;
    }

    public Image itemPreviewImage;
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI itemDesctiption;

    public Inventory inventory;
    public Transform slotContainer;
    public GameObject slotPrefab;
    public ItemWorldObj itemWorldObjPrefab;
    private Transform playerTransform;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }

        instance = this;
    }

    private void Start()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged += Refresh;
            Refresh();
        }

        if (playerTransform == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;
        }
    }

    public void ToggleUI()
    {
        gameObject.SetActive(!this.gameObject.activeSelf);
    }

    public void CloseUI()
    {
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
    }

    public void OnPointerExit(PointerEventData eventData)
    {
    }

    public void SetPlayerTransform(Transform t)
    {
        playerTransform = t;
        if (inventory != null)
            Refresh();
    }

    public void SetInventory(Inventory inv)
    {
        if (inv == null)
        {
            Debug.LogWarning("[InventoryUI] SetInventory called with null");
            return;
        }

        if (inventory == inv)
        {
            Refresh();
            return;
        }

        if (inventory != null)
            inventory.OnInventoryChanged -= Refresh;

        inventory = inv;
        inventory.OnInventoryChanged += Refresh;
        Refresh();
    }

    public void Refresh()
    {
        if (slotContainer == null) return;

        for (var i = slotContainer.childCount - 1; i >= 0; i--)
        {
            var child = slotContainer.GetChild(i);
            if (child != null)
                Destroy(child.gameObject);
        }

        if (inventory == null) return;

        foreach (var slot in inventory.slots)
        {
            var go = Instantiate(slotPrefab, slotContainer);
            var slotUI = go.GetComponent<InventorySlotUI>();
            slotUI.Init(this, inventory, itemWorldObjPrefab, playerTransform);
            slotUI.SetSlot(slot);
            slotUI.useButton.onClick.AddListener(slotUI.OnUseButton);
            slotUI.dropButton.onClick.AddListener(slotUI.OnDropButton);
        }
    }
}