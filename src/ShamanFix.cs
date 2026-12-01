using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using HarmonyLib;

namespace ShamanUnofficialPatch
{
    /// <summary>
    /// The two changes, both made in memory when ShamanMod.dll loads.
    /// 1. Body name. Game 1.5.0 added its own enemy body "AcolyteBody". Shaman's summon body has the same name, so the body
    ///    catalog throws on the duplicate and the loading screen stalls at 99%. Shaman names each body from BodyInfo.bodyName
    ///    in Prefabs.CreateBodyPrefab(string, string, BodyInfo), so a prefix there renames a clashing name to "Shaman" + name.
    ///    Its doppelganger master is named from the same BodyInfo later, so it follows.
    /// 2. invisibilityCount. Game 1.5.0 turned CharacterModel.invisibilityCount from a field into a property, so
    ///    Prefabs.SetupCharacterModel(GameObject, CustomRendererInfo[]) throws MissingFieldException the first time it runs
    ///    and Shaman's bodies are never set up. That method is rebuilt in memory from the installed ShamanMod.dll with its one
    ///    store to the old field turned into a call to the new property's setter, and its two callers (the one-argument
    ///    overload and CharacterBase.InitializeCharacterModel) are pointed at the rebuilt copy.
    /// Each part checks for the shape it expects and leaves Shaman alone, with a log line, when it doesn't find it.
    /// </summary>
    internal static class ShamanFix
    {
        const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;

        /// <summary>Shaman body names the game itself now uses (game 1.5.0 added its own Acolyte).</summary>
        internal static readonly HashSet<string> ClashingBodies = new HashSet<string> { "AcolyteBody" };

        static FieldInfo bodyNameField;   // BodyInfo.bodyName
        static MethodInfo original;       // Shaman's two-argument SetupCharacterModel
        static MethodInfo rebuilt;        // the in-memory copy that uses the property; held for the life of the game
        static int redirected;            // call sites pointed at the rebuilt copy

        public static void Apply(Harmony h, Assembly shaman)
        {
            var prefabs = shaman.GetType("ShamanMod.Modules.Prefabs");
            if (prefabs == null)
            {
                Preloader.Log.LogWarning("ShamanMod.Modules.Prefabs not found (a different Shaman version?), so nothing was changed");
                return;
            }
            var methods = prefabs.GetMethods(Any);
            ApplyRename(h, methods);      // first, and on its own: without it, a Shaman that loads stalls the loading screen
            ApplyRebuild(h, shaman, methods);
        }

        static void ApplyRename(Harmony h, MethodInfo[] methods)
        {
            try
            {
                // The BodyInfo type is taken from the helper's own third parameter.
                var create = methods.FirstOrDefault(m => m.Name == "CreateBodyPrefab" && m.GetParameters().Length == 3
                    && m.GetParameters()[0].ParameterType == typeof(string) && m.GetParameters()[1].ParameterType == typeof(string)
                    && m.GetParameters()[2].ParameterType.Name == "BodyInfo");
                bodyNameField = create?.GetParameters()[2].ParameterType.GetField("bodyName", Any);
                if (create == null || bodyNameField == null || bodyNameField.FieldType != typeof(string))
                {
                    Preloader.Log.LogWarning("Body rename not applied: Prefabs.CreateBodyPrefab(string, string, BodyInfo) or BodyInfo.bodyName " +
                        "not found (a different Shaman version?). Its AcolyteBody will clash with the game's own and stall loading at 99%");
                    return;
                }
                h.Patch(create, prefix: M(nameof(RenamePrefix)));
                Preloader.Log.LogInfo("Body rename ready: a Shaman body named like one of the game's own (AcolyteBody) will be registered as Shaman<name>");
            }
            catch (Exception e)
            {
                Preloader.Log.LogError("Body rename failed to apply: " + e);
            }
        }

        static void ApplyRebuild(Harmony h, Assembly shaman, MethodInfo[] methods)
        {
            try
            {
                original = methods.FirstOrDefault(m => m.Name == "SetupCharacterModel" && m.GetParameters().Length == 2);
                var oneArg = methods.FirstOrDefault(m => m.Name == "SetupCharacterModel" && m.GetParameters().Length == 1);
                var init = shaman.GetType("ShamanMod.Modules.Characters.CharacterBase")?.GetMethod("InitializeCharacterModel", Any);
                if (original == null || oneArg == null || init == null)
                {
                    Preloader.Log.LogWarning("Model setup not changed: Prefabs.SetupCharacterModel or CharacterBase.InitializeCharacterModel not found (a different Shaman version?)");
                    return;
                }
                var setter = Type.GetType("RoR2.CharacterModel, RoR2")?.GetProperty("invisibilityCount", Any)?.GetSetMethod(true);
                if (setter == null || setter.GetParameters().Length != 1)
                {
                    Preloader.Log.LogWarning("Model setup not changed: the game has no CharacterModel.invisibilityCount property setter (game updated?)");
                    return;
                }
                string path = shaman.Location;
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                    path = Directory.GetFiles(Paths.PluginPath, "ShamanMod.dll", SearchOption.AllDirectories).FirstOrDefault();
                rebuilt = FieldToPropertyReEmit.Build(original, path, "RoR2.CharacterModel", "invisibilityCount", setter, out string why, out bool notNeeded);
                if (notNeeded)
                {
                    Preloader.Log.LogInfo("Model setup needs no change: this Shaman no longer writes the old invisibilityCount field");
                    return;
                }
                if (rebuilt == null)
                {
                    Preloader.Log.LogWarning("Model setup not changed: " + why);
                    return;
                }
                redirected = 0;
                h.Patch(init, transpiler: M(nameof(RedirectTranspiler)));
                h.Patch(oneArg, transpiler: M(nameof(RedirectTranspiler)));
                if (redirected == 2)
                    Preloader.Log.LogInfo("Model setup changed: Shaman now sets invisibilityCount through the game's property, so the Shaman and its Acolytes can load");
                else
                    Preloader.Log.LogWarning($"Model setup only partly changed: {redirected} of 2 call sites found (a different Shaman version?)");
            }
            catch (Exception e)
            {
                Preloader.Log.LogError("Model setup change failed to apply: " + e);
            }
        }

        static HarmonyMethod M(string name) => new HarmonyMethod(typeof(ShamanFix).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static));

        // Prefix on Prefabs.CreateBodyPrefab(bodyName, modelName, bodyInfo). Never skips the original, never throws.
        static void RenamePrefix(object bodyInfo)
        {
            try
            {
                if (bodyInfo == null || bodyNameField == null) return;
                var name = bodyNameField.GetValue(bodyInfo) as string;
                if (name == null || !ClashingBodies.Contains(name)) return;
                bodyNameField.SetValue(bodyInfo, "Shaman" + name);
                Preloader.Log.LogInfo($"Registered Shaman's '{name}' as 'Shaman{name}' (the game has its own {name})");
            }
            catch (Exception e)
            {
                Preloader.Log.LogError("Renaming a clashing body failed: " + e);
            }
        }

        // In the two callers, "call Prefabs.SetupCharacterModel(GameObject, CustomRendererInfo[])" becomes a call to the rebuilt
        // copy. Same signature and stack effect; the instruction is changed in place so its labels stay.
        static IEnumerable<CodeInstruction> RedirectTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            var code = instructions.ToList();
            if (rebuilt == null || original == null) return code;
            foreach (var ci in code)
            {
                if ((ci.opcode != OpCodes.Call && ci.opcode != OpCodes.Callvirt) || !(ci.operand is MethodInfo m)) continue;
                if (m.MetadataToken != original.MetadataToken || m.Module != original.Module) continue;
                ci.opcode = OpCodes.Call;
                ci.operand = rebuilt;
                redirected++;
            }
            return code;
        }
    }
}
