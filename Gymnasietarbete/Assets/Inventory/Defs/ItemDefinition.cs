using UnityEngine;
using UnityEngine.Pool;

public abstract class ItemDefinition : ScriptableObject
{
    public string Name;
    public Sprite icon;
    public bool isStackable = true;
    public bool removeOnUse = true; // consumeables
    public bool droppable = false;
    public string tooltipDescription;
    public string useButtonText = "Use";

    public virtual void Use(GameObject player)
    {
    }

    // Kallas när föremålet blir "equipped" (finns i inventoryt)
    public virtual void OnEquip(GameObject player)
    {
    }

    // Kallas när föremålet inte längre finns i inventoryt (drop/throw)
    public virtual void OnUnequip(GameObject player)
    {
    }
}