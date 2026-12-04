using System;
using System.Collections;
using System.Linq;
using HarmonyLib;
using RoR2;
using UnityEngine;

namespace ShamanUnofficialPatch
{
    /// <summary>
    /// 4. Second skin (issue #7). Shaman's second (mastery) skin puts a mesh made for 47 bones on a body that lists 57. The
    ///    game swaps only the mesh, so most body parts follow the wrong bone. Every skin change, in the lobby and in a run,
    ///    goes through SkinDef.ApplyAsync. A postfix there follows that skin change on Shaman's models only and keeps their
    ///    bones matched to the mesh (SkinBones). Other characters get the game's own result back, untouched.
    /// </summary>
    internal static class SkinFix
    {
        public static void Apply(Harmony h)
        {
            try
            {
                var apply = typeof(SkinDef).GetMethods().Where(m => m.Name == "ApplyAsync" && m.ReturnType == typeof(IEnumerator)
                    && m.GetParameters().Any(p => p.Name == "modelObject" && p.ParameterType == typeof(GameObject))).ToArray();
                if (apply.Length != 1)
                {
                    Preloader.Log.LogWarning($"Second skin not changed: expected one SkinDef.ApplyAsync(modelObject, ...), found {apply.Length} (a different game version?)");
                    return;
                }
                h.Patch(apply[0], postfix: new HarmonyMethod(AccessTools.Method(typeof(SkinFix), nameof(ApplyPostfix))));
                Preloader.Log.LogInfo("Second skin ready: Shaman's second skin will use the bones its mesh was made for");
            }
            catch (Exception e)
            {
                Preloader.Log.LogError("Second skin change failed to apply: " + e);
            }
        }

        static void ApplyPostfix(GameObject modelObject, ref IEnumerator __result)
        {
            var body = SkinBones.BodyOf(modelObject);
            if (body && __result != null) __result = SkinBones.Follow(__result, body);
        }
    }
}
