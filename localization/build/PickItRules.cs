using Mono.Cecil;
using Mono.Cecil.Cil;

internal static class PickItRules
{
    public static void Fix(ModuleDefinition module)
    {
        var plugin = module.GetType("PickIt.PickIt");
        var load = plugin.Methods.Single(m => m.Name == "LoadRuleFiles");
        // Continue into the existing enumeration and initialize all rule sets
        // on the first run too, immediately after creating the directory.
        var create = load.Body.Instructions.Single(i => i.Operand is MethodReference
            { Name: "CreateDirectory", DeclaringType.FullName: "System.IO.Directory" });
        var earlyReturn = create.Next.Next;
        if (create.Next.OpCode != OpCodes.Pop || earlyReturn.OpCode != OpCodes.Ret)
            throw new InvalidDataException("Unexpected PickIt rule directory initialization");
        load.Body.GetILProcessor().Replace(earlyReturn, Instruction.Create(OpCodes.Nop));

        // The settings UI can open before Initialise runs (e.g. a disabled plugin).
        var getter = plugin.Properties.Single(p => p.Name == "PickitFiles").GetMethod;
        var first = getter.Body.Instructions[0];
        var field = (FieldReference)getter.Body.Instructions.Single(i => i.OpCode == OpCodes.Ldfld).Operand;
        var il = getter.Body.GetILProcessor();
        il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
        il.InsertBefore(first, il.Create(OpCodes.Ldfld, field));
        il.InsertBefore(first, il.Create(OpCodes.Brtrue, first));
        il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
        il.InsertBefore(first, il.Create(OpCodes.Call, load));

        var helpers = module.GetType("Random_Features.Libs.ImGuiExtension");
        foreach (var combo in helpers.Methods.Where(m => m.Name == "ComboBox" && m.ReturnType.MetadataType == MetadataType.String))
        {
            var body = combo.Body.Instructions;
            il = combo.Body.GetILProcessor();
            var endCombo = (MethodReference)body.Single(i => i.Operand is MethodReference { Name: "EndCombo" }).Operand;
            var selected = body.Single(i => i.OpCode == OpCodes.Ret && i.Previous.Operand is MethodReference { Name: "get_Item" });
            il.InsertBefore(selected, il.Create(OpCodes.Call, endCombo));

            // Empty lists have no selectable files. Preserve the saved value
            // and draw a hint in place of the empty popup.
            first = body[0];
            var count = (MethodReference)body.Single(i => i.Operand is MethodReference { Name: "get_Count" }).Operand;
            var hint = il.Create(OpCodes.Ldarg_0);
            il.InsertBefore(first, il.Create(OpCodes.Ldarg_2));
            il.InsertBefore(first, il.Create(OpCodes.Brfalse, hint));
            il.InsertBefore(first, il.Create(OpCodes.Ldarg_2));
            il.InsertBefore(first, il.Create(OpCodes.Callvirt, count));
            il.InsertBefore(first, il.Create(OpCodes.Brtrue, first));
            il.InsertBefore(first, hint);
            il.InsertBefore(first, il.Create(OpCodes.Ldstr, "：暂无规则文件（Pickit Rules/*.txt）"));
            il.InsertBefore(first, il.Create(OpCodes.Call, module.ImportReference(typeof(string).GetMethod("Concat", [typeof(string), typeof(string)])!)));
            var text = endCombo.DeclaringType.Resolve().Methods.Single(m => m.Name == "TextUnformatted" &&
                m.Parameters.Count == 1 && m.Parameters[0].ParameterType.MetadataType == MetadataType.String);
            il.InsertBefore(first, il.Create(OpCodes.Call, module.ImportReference(text)));
            var changed = combo.Parameters.SingleOrDefault(p => p.IsOut);
            if (changed != null)
            {
                il.InsertBefore(first, il.Create(OpCodes.Ldarg, changed));
                il.InsertBefore(first, il.Create(OpCodes.Ldc_I4_0));
                il.InsertBefore(first, il.Create(OpCodes.Stind_I1));
            }
            il.InsertBefore(first, il.Create(OpCodes.Ldarg_1));
            il.InsertBefore(first, il.Create(OpCodes.Ret));
        }
    }
}
