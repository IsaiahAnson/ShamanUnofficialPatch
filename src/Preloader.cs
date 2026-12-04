// Shaman Unofficial Patch: a BepInEx 5 preloader patcher for Risk of Rain 2.
// Lets the deprecated Shaman mod (StormRiders-Shaman 1.2.0) load on game 1.5.x. None of Shaman's code or files are
// included: its types and methods are named here as strings, and the four changes are made in memory once its DLL loads.
// Nothing is written to disk. Remove this DLL to undo everything.
// AI disclosure: written with Claude (Anthropic) under the author's direction. See README.md.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using BepInEx.Logging;
using HarmonyLib;
using Mono.Cecil;

namespace ShamanUnofficialPatch
{
    public static class Preloader
    {
        // BepInEx patcher contract. No game DLL is changed at preload, so the target list is empty and Patch never runs.
        public static IEnumerable<string> TargetDLLs { get; } = new string[0];
        public static void Patch(AssemblyDefinition assembly) { }

        internal const string HarmonyId = "shaman.unofficialpatch";
        internal static ManualLogSource Log;
        static int seen;   // 1 once ShamanMod has loaded

        // Runs after the preloader and before any plugin loads. Shaman builds its survivor in its own Awake, so the changes
        // have to be in place the moment its DLL loads, which a normal plugin can't guarantee.
        public static void Finish()
        {
            Log = BepInEx.Logging.Logger.CreateLogSource("Shaman Unofficial Patch");
            AppDomain.CurrentDomain.AssemblyLoad += (_, e) => OnAssemblyLoad(e.LoadedAssembly);
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                OnAssemblyLoad(asm);
        }

        static void OnAssemblyLoad(Assembly asm)
        {
            if (NameOf(asm) != "ShamanMod" || Interlocked.Exchange(ref seen, 1) != 0) return;
            try
            {
                Log.LogInfo($"Shaman found (assembly {asm.GetName().Version})");
                var h = new Harmony(HarmonyId);
                if (CompatShieldHandlesShaman())
                    Log.LogInfo("CompatShield's ShamanModelFix is on and makes the body rename and model setup changes, so this patch leaves those two to it");
                else
                    ShamanFix.Apply(h, asm);
                DisplayFix.Apply(h, asm);   // CompatShield has no item display or skin change, so these two always apply
                SkinFix.Apply(h);
            }
            catch (Exception e)
            {
                Log.LogError("Not applied: " + e);
            }
        }

        // CompatShield (the author's earlier, private patcher) makes the same two changes. Running both would patch the same
        // methods twice, so this patch steps aside while CompatShield's ShamanModelFix setting is on.
        static bool CompatShieldHandlesShaman()
        {
            var cs = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => NameOf(a) == "CompatShield");
            if (cs == null || cs.GetType("CompatShield.ShamanModelFix") == null) return false;
            var flag = cs.GetType("CompatShield.CompatShieldPatcher")?.GetField("shamanModelFix", BindingFlags.NonPublic | BindingFlags.Static);
            if (flag != null && flag.FieldType == typeof(bool)) return (bool)flag.GetValue(null);
            return true;   // a CompatShield with the fix but a different layout: assume its default, on
        }

        static string NameOf(Assembly asm)
        {
            try { return asm.GetName().Name; }
            catch { return null; }
        }
    }
}
