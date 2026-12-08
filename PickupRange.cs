using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

[BepInPlugin("pickuprange", "Pickup Range", "1.0.0")] // x-release-please-version
public class PickupRangePlugin : BaseUnityPlugin
{
    private static ConfigEntry<float> factor;
    private static ManualLogSource log;

    private void Awake()
    {
        log = Logger;
        factor = Config.Bind("General", "Factor", 10f,
            new ConfigDescription(
                "Multiplies the pickup range of your character. 1 = original game. Restart the game to apply changes.",
                new AcceptableValueRange<float>(1f, 100f)));

        var start = AccessTools.Method("flanne.PlayerController:Start");
        if (start == null)
        {
            Logger.LogError("flanne.PlayerController.Start not found - the game was probably updated. Mod inactive.");
            return;
        }

        new Harmony("pickuprange").Patch(start,
            postfix: new HarmonyMethod(typeof(PickupRangePlugin), "EnlargePickupper"));
        Logger.LogInfo("Patched player start, factor " + factor.Value);
    }

    // The game applies pickup range upgrades to the scale of this object.
    // Changing the collider radius instead keeps those upgrades working.
    private static void EnlargePickupper(Component __instance)
    {
        GameObject pickupper = GameObject.FindGameObjectWithTag("Pickupper");
        CircleCollider2D circle = pickupper == null ? null : pickupper.GetComponent<CircleCollider2D>();
        if (circle == null)
        {
            log.LogError("Pickup collider not found. Mod inactive for this run.");
            return;
        }

        float before = circle.radius;
        circle.radius = before * factor.Value;
        log.LogInfo("Pickup radius " + before + " -> " + circle.radius);
    }
}
