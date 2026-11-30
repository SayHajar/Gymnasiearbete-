using UnityEngine;
using UnityEngine.Rendering.Universal;

[CreateAssetMenu(fileName = "TorchDef", menuName = "Scriptable Objects/TorchDef")]
public class TorchDef : ItemDefinition
{
    // Toggla facklan med "Use"-knappen (bara medan den finns i inventoryt)
    public override void Use(GameObject player)
    {
        var light = FindLight(player);
        if (light == null)
        {
            Debug.LogError("[Torch] Hittade ingen Light2D på spelaren");
            return;
        }

        light.enabled = !light.enabled;
        Debug.Log($"[Torch] Ljus {(light.enabled ? "på" : "av")}");
    }

    // Facklan tas upp / finns i inventoryt -> ljuset är på
    public override void OnEquip(GameObject player)
    {
        var light = FindLight(player);
        if (light != null)
            light.enabled = true;
    }

    // Facklan droppas / kastas -> ljuset släcks
    public override void OnUnequip(GameObject player)
    {
        var light = FindLight(player);
        if (light != null)
            light.enabled = false;
    }

    private static Light2D FindLight(GameObject player)
    {
        if (player == null) return null;

        // includeInactive = true, annars hittas inte ljuset om dess GameObject är avstängt
        return player.GetComponentInChildren<Light2D>(true);
    }
}
