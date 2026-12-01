using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace ShamanUnofficialPatch
{
    /// <summary>
    /// 3. Item displays (game 1.5.1, issue #1). Shaman fills its list of item display prefabs from the game's Mage and Lunar
    ///    Exploder display rule sets, reading only each rule's followerPrefab. On 1.5.1 some of the game's rules carry only an
    ///    Addressables reference (followerPrefabAddress), so those displays never reach Shaman's list. One of them is the
    ///    Royal Capacitor arm, which AddCustomLightningArm looks up directly: it throws KeyNotFoundException, and Shaman's
    ///    Awake stops before its survivor, Acolytes and content pack are set up.
    ///    A postfix on PopulateDisplaysFromBody(bodyName) adds each address-only display to Shaman's list under the key Shaman
    ///    itself uses (the prefab name in lower case). A prefix on AddCustomLightningArm loads the arm by its address if it's
    ///    still missing, and skips only that method, with a warning, if even that fails.
    /// No Unity or game types appear in this class's fields or in Apply's signature, so nothing loads the game's assemblies
    /// before Shaman itself loads.
    /// </summary>
    internal static class DisplayFix
    {
        const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
        const string ArmKey = "displaylightningarmright";
        const string ArmAddress = "RoR2/Base/Lightning/DisplayLightningArmRight.prefab";

        static FieldInfo prefabsField;      // ItemDisplays.itemDisplayPrefabs: Dictionary<string, GameObject>
        static FieldInfo checkCountField;   // ItemDisplays.itemDisplayCheckCount: Dictionary<string, int>, kept in step
        static FieldInfo checkAssetField;   // ItemDisplays.itemDisplayCheckAsset: Dictionary<string, Object>, kept in step
        static Dictionary<string, object> loadedByKey;   // address -> loaded prefab (or null), so each loads once

        public static void Apply(Harmony h, Assembly shaman)
        {
            try
            {
                if (typeof(ItemDisplayRule).GetField("followerPrefabAddress", Any) == null)
                {
                    Preloader.Log.LogInfo("Item displays need no change: this game's display rules have no addresses");
                    return;
                }
                var type = shaman.GetType("ShamanMod.Modules.ItemDisplays");
                var populate = type?.GetMethod("PopulateDisplaysFromBody", Any, null, new[] { typeof(string) }, null);
                var arm = type?.GetMethod("AddCustomLightningArm", Any, null, Type.EmptyTypes, null);
                prefabsField = StaticDictionary(type, "itemDisplayPrefabs", typeof(IDictionary<string, GameObject>));
                if (populate == null || arm == null || prefabsField == null)
                {
                    Preloader.Log.LogWarning("Item displays not changed: ItemDisplays.PopulateDisplaysFromBody, AddCustomLightningArm or " +
                        "itemDisplayPrefabs not found (a different Shaman version?)");
                    return;
                }
                checkCountField = StaticDictionary(type, "itemDisplayCheckCount", typeof(IDictionary<string, int>));
                checkAssetField = StaticDictionary(type, "itemDisplayCheckAsset", typeof(IDictionary<string, UnityEngine.Object>));
                h.Patch(populate, postfix: M(nameof(PopulatePostfix)));
                h.Patch(arm, prefix: M(nameof(ArmPrefix)));
                Preloader.Log.LogInfo("Item displays ready: displays the game now loads by address will be added to Shaman's display list");
            }
            catch (Exception e)
            {
                Preloader.Log.LogError("Item display change failed to apply: " + e);
            }
        }

        static FieldInfo StaticDictionary(Type type, string name, Type want)
        {
            var f = type?.GetField(name, Any);
            return f != null && f.IsStatic && want.IsAssignableFrom(f.FieldType) ? f : null;
        }

        static HarmonyMethod M(string name) => new HarmonyMethod(typeof(DisplayFix).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static));

        static IDictionary<string, GameObject> Prefabs() => prefabsField?.GetValue(null) as IDictionary<string, GameObject>;

        // Postfix on ItemDisplays.PopulateDisplaysFromBody(string bodyName). Never throws.
        static void PopulatePostfix(object[] __args)
        {
            string bodyName = __args != null && __args.Length > 0 ? __args[0] as string : null;
            try
            {
                AddAddressOnlyDisplays(bodyName);
            }
            catch (Exception e)
            {
                Preloader.Log.LogError($"Item displays from {bodyName}: adding the address-only displays failed: {e}");
            }
        }

        static void AddAddressOnlyDisplays(string bodyName)
        {
            var list = Prefabs();
            if (list == null || string.IsNullOrEmpty(bodyName)) return;
            var set = RuleSetOf(bodyName);
            if (!set || set.keyAssetRuleGroups == null) return;   // Shaman logs a missing rule set itself
            var counts = checkCountField?.GetValue(null) as IDictionary<string, int>;
            var assets = checkAssetField?.GetValue(null) as IDictionary<string, UnityEngine.Object>;
            int addressOnly = 0, added = 0, failed = 0;
            foreach (var group in set.keyAssetRuleGroups)
            {
                var rules = group.displayRuleGroup.rules;
                if (rules == null) continue;
                foreach (var rule in rules)
                {
                    if (rule.followerPrefab) continue;   // Shaman reads these itself
                    var address = rule.followerPrefabAddress;
                    if (address == null || !address.RuntimeKeyIsValid()) continue;
                    addressOnly++;
                    var prefab = Load(address.RuntimeKey?.ToString());
                    if (!prefab)
                    {
                        failed++;
                        continue;
                    }
                    var key = prefab.name?.ToLowerInvariant();
                    if (string.IsNullOrEmpty(key) || list.ContainsKey(key)) continue;
                    list[key] = prefab;
                    if (counts != null) counts[key] = 0;
                    if (assets != null) assets[key] = group.keyAsset;
                    added++;
                }
            }
            Preloader.Log.LogInfo($"Item displays from {bodyName}: {addressOnly} of the game's rules have only an address; " +
                $"added {added} display(s) to Shaman's list" + (failed > 0 ? $", {failed} failed to load" : ""));
        }

        // The game's own lookup: body prefab -> model -> CharacterModel -> its display rule set.
        static ItemDisplayRuleSet RuleSetOf(string bodyName)
        {
            var body = LegacyResourcesAPI.Load<GameObject>("Prefabs/CharacterBodies/" + bodyName);
            if (!body) return null;
            var locator = body.GetComponent<ModelLocator>();
            if (!locator || !locator.modelTransform) return null;
            var model = locator.modelTransform.GetComponent<CharacterModel>();
            return model ? model.itemDisplayRuleSet : null;
        }

        static GameObject Load(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            if (loadedByKey == null) loadedByKey = new Dictionary<string, object>();
            if (loadedByKey.TryGetValue(key, out var cached)) return cached as GameObject;
            GameObject prefab = null;
            try
            {
                prefab = Addressables.LoadAssetAsync<GameObject>(key).WaitForCompletion();
            }
            catch (Exception e)
            {
                Preloader.Log.LogWarning($"Item display at address {key} failed to load: {e.Message}");
            }
            loadedByKey[key] = prefab;
            return prefab;
        }

        // Prefix on ItemDisplays.AddCustomLightningArm(). The original runs as normal when the game's Royal Capacitor arm is in
        // Shaman's list (normally added by the postfix above). Otherwise the arm is loaded by its address; if even that fails,
        // only this method is skipped, so Shaman's startup carries on without its custom arm display.
        static bool ArmPrefix()
        {
            try
            {
                var list = Prefabs();
                if (list == null)
                {
                    Preloader.Log.LogWarning("Item displays: Shaman's display list is missing, so its custom Royal Capacitor arm display was skipped");
                    return false;
                }
                if (list.TryGetValue(ArmKey, out var have) && have) return true;
                var arm = Load(ArmAddress);
                if (arm)
                {
                    list[ArmKey] = arm;
                    Preloader.Log.LogInfo("Item displays: loaded the Royal Capacitor arm (DisplayLightningArmRight) by its address for Shaman's custom arm display");
                    return true;
                }
                Preloader.Log.LogWarning("Item displays: the game's Royal Capacitor arm (DisplayLightningArmRight) wasn't found, so Shaman's custom arm " +
                    "display was skipped. Shaman still loads; only that one display is missing on it");
                return false;
            }
            catch (Exception e)
            {
                Preloader.Log.LogError("Item displays: checking for the Royal Capacitor arm failed, so Shaman's custom arm display was skipped: " + e);
                return false;
            }
        }
    }
}
