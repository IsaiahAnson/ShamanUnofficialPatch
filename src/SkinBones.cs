using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ShamanUnofficialPatch
{
    /// <summary>
    /// Keeps the bones of a Shaman model in step with the mesh it wears (change 4, see SkinFix). A mesh finds its bones by
    /// their position in the renderer's list. Shaman's body lists ten bones that the second skin's mesh doesn't have, so
    /// those are left out while that mesh is on, and the original list is put back when it comes off.
    /// </summary>
    internal static class SkinBones
    {
        const string BodyPart = "shaman";   // the body's name inside both the in-game and the lobby model
        const string SecondSkinMesh = "shamanMasteryMesh";
        static readonly HashSet<string> NotInSecondSkin = new HashSet<string>
        {
            "Pupil", "StaffOrb", "Coat1.L", "Coat2.L", "Coat3.L", "Coat4.L", "Coat1.R", "Coat2.R", "Coat3.R", "Coat4.R"
        };

        // Bodies wearing the second skin: instance ID -> the Transform[] to put back.
        static readonly Dictionary<int, object> originals = new Dictionary<int, object>();
        static bool logged, warned;

        /// <summary>The Shaman body inside a character model, or null for every other character.</summary>
        public static SkinnedMeshRenderer BodyOf(GameObject model)
        {
            var part = model ? model.transform.Find(BodyPart) : null;
            return part ? part.GetComponent<SkinnedMeshRenderer>() : null;
        }

        /// <summary>Runs the game's skin change as it is, matching the bones after each step so no frame shows the wrong ones.</summary>
        public static IEnumerator Follow(IEnumerator game, SkinnedMeshRenderer body)
        {
            while (true)
            {
                bool more = game.MoveNext();
                Match(body);
                if (!more) yield break;
                yield return game.Current;
            }
        }

        /// <summary>Gives the body the bones its current mesh needs. Never throws.</summary>
        public static void Match(SkinnedMeshRenderer body)
        {
            try
            {
                if (!body) return;
                int id = body.GetInstanceID();
                var mesh = body.sharedMesh;
                bool second = mesh && mesh.name == SecondSkinMesh;
                if (second == originals.ContainsKey(id)) return;
                if (second)
                {
                    LeaveOutExtraBones(body, id, mesh);
                }
                else
                {
                    body.bones = (Transform[])originals[id];
                    originals.Remove(id);
                }
            }
            catch (Exception e)
            {
                Warn("matching the bones failed: " + e);
            }
        }

        static void LeaveOutExtraBones(SkinnedMeshRenderer body, int id, Mesh mesh)
        {
            var all = body.bones;
            var kept = Array.FindAll(all, b => !b || !NotInSecondSkin.Contains(b.name));
            int needed = mesh.bindposes.Length;   // 0 if the game can't read it from this mesh
            if (kept.Length == all.Length || needed == all.Length) return;   // the bones already fit
            if (all.Length - kept.Length != NotInSecondSkin.Count || (needed != 0 && needed != kept.Length))
            {
                Warn($"not changed, its bones aren't the ones expected (a different Shaman version?): {all.Length} on the body, " +
                    $"{kept.Length} kept, {needed} in the mesh");
                return;
            }
            ForgetRemovedModels();
            originals[id] = all;
            body.bones = kept;
            if (logged) return;
            logged = true;
            Preloader.Log.LogInfo($"Second skin: using {kept.Length} of the body's {all.Length} bones (its mesh has {needed})");
        }

        static void ForgetRemovedModels()
        {
            foreach (var id in new List<int>(originals.Keys))
                if (!((Transform[])originals[id])[0]) originals.Remove(id);
        }

        static void Warn(string what)
        {
            if (warned) return;
            warned = true;
            Preloader.Log.LogWarning("Second skin: " + what);
        }
    }
}
