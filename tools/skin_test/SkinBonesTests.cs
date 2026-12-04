// Offline tests for src/SkinBones.cs. Run: dotnet run --project tools/skin_test
// Unity only runs inside the game, so UnityStubs.cs stands in for the few Unity members SkinBones uses. The bone names are
// made up apart from the ones SkinBones itself names; tools/check_skin.py checks those against the installed Shaman.

using System;
using System.Collections;
using System.Linq;
using ShamanUnofficialPatch;
using UnityEngine;

static class SkinBonesTests
{
    static int passed, failed;

    static void Check(string what, bool ok)
    {
        if (ok) passed++; else failed++;
        Console.WriteLine((ok ? "PASS  " : "FAIL  ") + what);
    }

    static readonly string[] Extra = { "Pupil", "StaffOrb", "Coat1.L", "Coat2.L", "Coat3.L", "Coat4.L", "Coat1.R", "Coat2.R", "Coat3.R", "Coat4.R" };
    static readonly string[] FullOrder = new[] { "Root", "Head", "Pupil", "UpperArm.L", "StaffOrb", "Hand.L" }.Concat(Extra.Skip(2)).Concat(new[] { "Foot.L" }).ToArray();
    static readonly string[] MasteryOrder = { "Root", "Head", "UpperArm.L", "Hand.L", "Foot.L" };

    static readonly Mesh Default = new Mesh("shamanMesh", FullOrder.Length);
    static readonly Mesh Mastery = new Mesh("shamanMasteryMesh", MasteryOrder.Length);

    static GameObject Model(out SkinnedMeshRenderer body, string child = "shaman", string[] bones = null)
    {
        var model = new GameObject("mdlShaman");
        body = new SkinnedMeshRenderer { sharedMesh = Default, bones = (bones ?? FullOrder).Select(n => new Transform(n)).ToArray() };
        model.transform.Add(new Transform(child) { component = body });
        return model;
    }

    static string[] Names(SkinnedMeshRenderer r) => r.bones.Select(b => b.name).ToArray();

    // The game's skin coroutine: waits a frame, swaps the mesh, waits another frame, ends.
    static IEnumerator GameSkin(SkinnedMeshRenderer body, Mesh mesh)
    {
        yield return "first";
        body.sharedMesh = mesh;
        yield return "second";
    }

    static void Wear(GameObject model, SkinnedMeshRenderer body, Mesh mesh)
    {
        var steps = SkinBones.Follow(GameSkin(body, mesh), SkinBones.BodyOf(model));
        while (steps.MoveNext()) { }
    }

    static int Main()
    {
        var model = Model(out var body);
        var original = body.bones;
        Wear(model, body, Mastery);
        Check("second skin gets its own bones, in its own order", Names(body).SequenceEqual(MasteryOrder));
        Wear(model, body, Mastery);
        Check("applying the second skin twice changes nothing more", Names(body).SequenceEqual(MasteryOrder));
        Wear(model, body, Default);
        Check("switching back restores the original bones", body.bones.SequenceEqual(original));
        Wear(model, body, Mastery);
        Check("switching again works", Names(body).SequenceEqual(MasteryOrder));

        model = Model(out body);
        Wear(model, body, Default);
        Check("the default skin is never touched", body.bonesSet == 1);

        model = Model(out body);
        var other = Model(out var otherBody);
        Wear(model, body, Mastery);
        Wear(other, otherBody, Default);
        Check("two Shamans don't affect each other", Names(body).SequenceEqual(MasteryOrder) && Names(otherBody).SequenceEqual(FullOrder));

        model = Model(out body);
        var steps = SkinBones.Follow(GameSkin(body, Mastery), body);
        Check("the game's own waits are passed on", steps.MoveNext() && (string)steps.Current == "first" && Names(body).SequenceEqual(FullOrder));
        Check("bones change in the same step as the mesh", steps.MoveNext() && (string)steps.Current == "second" && Names(body).SequenceEqual(MasteryOrder));
        Check("it ends when the game's code ends", !steps.MoveNext());

        Check("other characters are skipped", SkinBones.BodyOf(Model(out _, child: "commando")) == null);
        Check("a missing model is skipped", SkinBones.BodyOf(null) == null);

        model = Model(out body, bones: FullOrder.Where(n => n != "Coat3.R").ToArray());
        Wear(model, body, Mastery);
        Check("a body without all the expected bones is left alone", body.bonesSet == 1);

        model = Model(out body);
        Wear(model, body, new Mesh("shamanMasteryMesh", FullOrder.Length));
        Check("a second skin that already fits the body is left alone", body.bonesSet == 1);

        model = Model(out body);
        Wear(model, body, new Mesh("shamanMasteryMesh", 0));
        Check("works when the mesh's bone count can't be read", Names(body).SequenceEqual(MasteryOrder));

        model = Model(out body, bones: MasteryOrder);
        int warnings = Preloader.Log.Warnings;
        Wear(model, body, Mastery);
        Check("a copy that already has the right bones is left alone, without a warning", body.bonesSet == 1 && Preloader.Log.Warnings == warnings);

        model = Model(out body);
        Wear(model, body, Mastery);
        body.Destroy();
        bool threw = false;
        try { SkinBones.Match(body); } catch { threw = true; }
        Check("a model removed partway is ignored", !threw);

        Console.WriteLine($"\n{passed} passed, {failed} failed");
        return failed == 0 ? 0 : 1;
    }
}
