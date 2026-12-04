// Stand-ins for the few Unity members src/SkinBones.cs uses, so its logic can run outside the game. Test use only.

using System;
using System.Collections.Generic;

namespace UnityEngine
{
    public struct Matrix4x4 { }

    public class Object
    {
        static int nextId;
        readonly int id = ++nextId;
        bool destroyed;
        public string name = "";
        public int GetInstanceID() => id;
        public void Destroy() => destroyed = true;
        public static implicit operator bool(Object o) => !ReferenceEquals(o, null) && !o.destroyed;
        public static bool operator ==(Object a, Object b) => ReferenceEquals(a, b) || (!a && !b);
        public static bool operator !=(Object a, Object b) => !(a == b);
        public override bool Equals(object o) => o is Object u && this == u;
        public override int GetHashCode() => id;
    }

    public class Mesh : Object
    {
        readonly int bones;
        public Mesh(string name, int bones) { this.name = name; this.bones = bones; }
        public Matrix4x4[] bindposes => new Matrix4x4[bones];
    }

    public class Component : Object { }

    public class SkinnedMeshRenderer : Component
    {
        Transform[] list;
        public int bonesSet;
        Mesh mesh;
        public Mesh sharedMesh { get => Live(mesh); set => mesh = value; }
        public Transform[] bones { get => Live((Transform[])list.Clone()); set { list = value; bonesSet++; } }
        T Live<T>(T value) => this ? value : throw new NullReferenceException("destroyed");
    }

    public class Transform : Component
    {
        readonly List<Transform> children = new List<Transform>();
        public Component component;
        public Transform(string name) { this.name = name; }
        public void Add(Transform child) => children.Add(child);
        public Transform Find(string child) => children.Find(c => c.name == child);
        public T GetComponent<T>() where T : Component => component as T;
    }

    public class GameObject : Object
    {
        public readonly Transform transform;
        public GameObject(string name) { this.name = name; transform = new Transform(name); }
    }
}

namespace ShamanUnofficialPatch
{
    class TestLog
    {
        public int Warnings;
        public void LogInfo(object message) { }
        public void LogWarning(object message) => Warnings++;
        public void LogError(object message) => Warnings++;
    }

    static class Preloader
    {
        public static readonly TestLog Log = new TestLog();
    }
}
