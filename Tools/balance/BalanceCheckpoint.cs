// Private V50 balance player only. The launcher checks the input DLL hash.
// Keep production guards, PalaceAdministration.Checkpoint, Written and all completion bookkeeping.
using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
class BalanceCheckpoint {
    static bool Calls(Instruction i,string type,string name) {
        var m=i.Operand as MethodReference;
        return m!=null && m.DeclaringType.Name==type && m.Name==name;
    }
    static void Main(string[] args) {
        using(var resolver=new DefaultAssemblyResolver()){ resolver.AddSearchDirectory(System.IO.Path.GetDirectoryName(args[0])); using(var asm=AssemblyDefinition.ReadAssembly(args[0],new ReaderParameters{AssemblyResolver=resolver})) {
            var saves=asm.MainModule.GetType("SaveGames");
            var checkpoint=saves.Methods.Single(m=>m.Name=="Checkpoint");
            var body=checkpoint.Body.Instructions;
            var palace=body.Single(i=>Calls(i,"PalaceAdministration","Checkpoint"));
            body.Single(i=>Calls(i,"SaveGames","Snapshot"));
            var atomic=body.First(i=>Calls(i,"SaveGames","AtomicWrite"));
            var archive=saves.NestedTypes.Single(t=>t.Name=="Archive");
            var il=checkpoint.Body.GetILProcessor();
            var before=palace.Next;
            Action<Instruction> add=i=>il.InsertBefore(before,i);
            add(il.Create(OpCodes.Newobj,archive.Methods.Single(m=>m.IsConstructor && !m.IsStatic)));
            add(il.Create(OpCodes.Dup));
            add(il.Create(OpCodes.Ldarg_0));
            add(il.Create(OpCodes.Stfld,archive.Fields.Single(f=>f.Name=="phase")));
            add(il.Create(OpCodes.Dup));
            add(il.Create(OpCodes.Call,saves.Methods.Single(m=>m.Name=="get_Sequence")));
            add(il.Create(OpCodes.Ldc_I4_1));
            add(il.Create(OpCodes.Add));
            add(il.Create(OpCodes.Stfld,archive.Fields.Single(f=>f.Name=="sequence")));
            var local=checkpoint.Body.Variables.Single(v=>v.VariableType.FullName==archive.FullName);
            add(il.Create(OpCodes.Stloc,local));
            add(il.Create(OpCodes.Br,atomic.Next));
            // Save() callers in the driven campaign ignore its optional export string.
            var save=asm.MainModule.GetType("VariableSingleton").Methods.Single(m=>m.Name=="Save");
            var call=save.Body.Instructions.Single(i=>Calls(i,"SaveGames","Checkpoint"));
            var code=save.Body.GetILProcessor();
            var next=call.Next;
            code.InsertBefore(next,code.Create(OpCodes.Pop));
            code.InsertBefore(next,code.Create(OpCodes.Ldstr,""));
            code.InsertBefore(next,code.Create(OpCodes.Ret));
            asm.Write(args[1]); }
        }
    }
}


