using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Mono.Cecil;
using Cil = Mono.Cecil.Cil;

namespace ShamanUnofficialPatch
{
    /// <summary>
    /// Rebuilds, in memory, a method whose IL stores a field that a newer game turned into a property. The body is read from
    /// the installed DLL with Cecil (reflection can't read it: the dead field token stops it), every reference is imported into
    /// a MonoMod DynamicMethodDefinition, the one "stfld Type::field" becomes "callvirt set_field", and Generate() returns a
    /// method with the original's signature that callers can be pointed at. Nothing is written to disk.
    /// Returns null with a reason when the shape isn't the expected one; notNeeded is true when the store is gone.
    /// </summary>
    internal static class FieldToPropertyReEmit
    {
        public static MethodInfo Build(MethodInfo original, string assemblyPath, string typeFullName, string fieldName, MethodInfo setter,
            out string why, out bool notNeeded)
        {
            why = null;
            notNeeded = false;
            try
            {
                if (string.IsNullOrEmpty(assemblyPath) || !File.Exists(assemblyPath)) { why = "the installed ShamanMod.dll was not found"; return null; }
                using (var module = ModuleDefinition.ReadModule(assemblyPath))
                {
                    var type = module.GetType(original.DeclaringType.FullName.Replace('+', '/'));
                    var src = type?.Methods.FirstOrDefault(m => m.Name == original.Name && m.Parameters.Count == original.GetParameters().Length
                        && m.MetadataToken.ToInt32() == original.MetadataToken);
                    if (src == null || !src.HasBody) { why = original.Name + " not found in the DLL on disk"; return null; }
                    int stores = src.Body.Instructions.Count(i => IsStore(i, typeFullName, fieldName));
                    if (stores == 0) { notNeeded = true; return null; }
                    if (stores != 1) { why = $"{original.Name} stores {typeFullName}.{fieldName} {stores} times, not once (a different version?)"; return null; }
                    var dmd = new MonoMod.Utils.DynamicMethodDefinition(original.DeclaringType.Name + "_" + original.Name + "_rebuilt", original.ReturnType,
                        original.GetParameters().Select(p => p.ParameterType).ToArray());
                    CopyBody(src, dmd, typeFullName, fieldName, setter);
                    return dmd.Generate();
                }
            }
            catch (Exception e)
            {
                why = "rebuilding " + original.Name + " failed: " + e.GetType().Name + ": " + e.Message;
                return null;
            }
        }

        static bool IsStore(Cil.Instruction i, string typeFullName, string fieldName) =>
            i.OpCode == Cil.OpCodes.Stfld && i.Operand is FieldReference f && f.Name == fieldName && f.DeclaringType.FullName == typeFullName;

        static void CopyBody(MethodDefinition src, MonoMod.Utils.DynamicMethodDefinition dmd, string typeFullName, string fieldName, MethodInfo setter)
        {
            var body = dmd.Definition.Body;
            var mod = dmd.Module;
            body.InitLocals = src.Body.InitLocals;
            body.MaxStackSize = src.Body.MaxStackSize;
            foreach (var v in src.Body.Variables) body.Variables.Add(new Cil.VariableDefinition(mod.ImportReference(v.VariableType)));
            var map = new Dictionary<Cil.Instruction, Cil.Instruction>();
            var pending = new List<Cil.Instruction>();
            foreach (var i in src.Body.Instructions)
            {
                var n = Cil.Instruction.Create(Cil.OpCodes.Nop);
                n.OpCode = i.OpCode;
                n.Offset = i.Offset;
                switch (i.Operand)
                {
                    case null: break;
                    case FieldReference f when IsStore(i, typeFullName, fieldName):
                        n.OpCode = Cil.OpCodes.Callvirt; n.Operand = mod.ImportReference(setter); break;
                    case FieldReference f: n.Operand = mod.ImportReference(f); break;
                    case MethodReference m: n.Operand = mod.ImportReference(m); break;
                    case TypeReference t: n.Operand = mod.ImportReference(t); break;
                    case Cil.VariableDefinition v: n.Operand = body.Variables[v.Index]; break;
                    case ParameterDefinition p: n.Operand = dmd.Definition.Parameters[p.Index]; break;
                    case Cil.Instruction _: case Cil.Instruction[] _: n.Operand = i.Operand; pending.Add(n); break;
                    case CallSite _: throw new NotSupportedException("indirect call sites are not supported");
                    default: n.Operand = i.Operand; break;   // strings and numbers
                }
                map[i] = n;
                body.Instructions.Add(n);
            }
            foreach (var n in pending)
            {
                if (n.Operand is Cil.Instruction t) n.Operand = map[t];
                else n.Operand = ((Cil.Instruction[])n.Operand).Select(t2 => map[t2]).ToArray();
            }
            foreach (var hnd in src.Body.ExceptionHandlers)
            {
                body.ExceptionHandlers.Add(new Cil.ExceptionHandler(hnd.HandlerType)
                {
                    TryStart = Map(map, hnd.TryStart), TryEnd = Map(map, hnd.TryEnd), HandlerStart = Map(map, hnd.HandlerStart),
                    HandlerEnd = Map(map, hnd.HandlerEnd), FilterStart = Map(map, hnd.FilterStart),
                    CatchType = hnd.CatchType == null ? null : mod.ImportReference(hnd.CatchType),
                });
            }
        }

        static Cil.Instruction Map(Dictionary<Cil.Instruction, Cil.Instruction> map, Cil.Instruction i) => i == null ? null : map[i];
    }
}
