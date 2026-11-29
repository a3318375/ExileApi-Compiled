using System.Numerics;
using System.Reflection;
using Hexa.NET.ImGui;

internal static class VerifyPickIt
{
    public static void Run(string package)
    {
        var pickIt = Assembly.Load("PickIt");
        var type = pickIt.GetType("PickIt.PickIt")!;
        var plugin = Activator.CreateInstance(type)!;
        var pluginDir = Path.Combine(AppContext.BaseDirectory, "Plugins", "Compiled", "PickIt");
        var ruleDir = Path.Combine(pluginDir, "Pickit Rules");
        if (Directory.Exists(pluginDir)) throw new InvalidOperationException("PickIt fixture already exists");
        try
        {
            var settings = Activator.CreateInstance(pickIt.GetType("PickIt.PickItSettings")!);
            type.BaseType!.GetProperty("_Settings", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
                .SetValue(plugin, settings);
            var dir = type.GetProperty("DirectoryFullName")!;
            dir.DeclaringType!.GetProperty(dir.Name)!.SetValue(plugin, pluginDir);
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
            var files = type.GetProperty("PickitFiles", flags)!;
            if (((List<string>)files.GetValue(plugin)!).Count != 0 || !Directory.Exists(ruleDir))
                throw new InvalidDataException("First access must initialize a missing rules folder");
            var shipped = Path.Combine(package, "Plugins", "Compiled", "PickIt", "Pickit Rules");
            foreach (var file in Directory.GetFiles(shipped, "*.txt"))
                File.Copy(file, Path.Combine(ruleDir, Path.GetFileName(file)));
            const string name = "我的拾取规则";
            File.WriteAllText(Path.Combine(ruleDir, name + ".txt"), "# custom rule");
            type.GetMethod("LoadRuleFiles", flags)!.Invoke(plugin, null);
            var choices = (List<string>)files.GetValue(plugin)!;
            if (!choices.Contains("(Default) Normal") || !choices.Contains(name))
                throw new InvalidDataException("Reload did not find bundled and custom rules");
            // Put the custom rule first so the simulated click has a predictable target.
            choices.Sort((a, b) => a == b ? 0 : a == name ? -1 : b == name ? 1 : string.CompareOrdinal(a, b));
            ClickRule(pickIt, choices, name);
        }
        finally
        {
            if (Directory.Exists(pluginDir)) Directory.Delete(pluginDir, recursive: true);
        }
    }

    static void ClickRule(Assembly plugin, List<string> choices, string expected)
    {
        var combo = plugin.GetType("Random_Features.Libs.ImGuiExtension")!.GetMethods()
            .Single(m => m.Name == "ComboBox" && m.GetParameters().Any(p => p.IsOut));
        var flags = Enum.ToObject(combo.GetParameters()[4].ParameterType, (int)ImGuiComboFlags.HeightRegular);
        var io = ImGui.GetIO();
        Vector2 min = default, max = default;
        bool picked = false;
        void Frame(List<string>? files, Vector2 mouse, bool down)
        {
            io.AddMousePosEvent(mouse.X, mouse.Y);
            io.AddMouseButtonEvent(0, down);
            ImGui.NewFrame();
            ImGui.SetNextWindowPos(new Vector2(30, 30));
            ImGui.SetNextWindowSize(new Vector2(600, 480));
            ImGui.Begin("PickIt regression");
            uint scope = ImGui.GetID("scope");
            object?[] args = ["普通物品规则", "old", files, false, flags];
            var value = (string?)combo.Invoke(null, args);
            if (ImGui.GetID("scope") != scope) throw new InvalidDataException("PickIt left its combo popup open");
            if ((bool)args[3]!) { if (value != expected) throw new InvalidDataException("Wrong selection: " + value); picked = true; }
            else if (value != "old") throw new InvalidDataException("PickIt replaced a saved rule without selection");
            min = ImGui.GetItemRectMin();
            max = ImGui.GetItemRectMax();
            ImGui.End();
            ImGui.EndFrame();
        }
        Frame(null, Vector2.Zero, false);
        Frame([], Vector2.Zero, false);
        Frame(choices, Vector2.Zero, false);
        var selector = (min + max) / 2;
        var row = new Vector2(min.X + 30, max.Y + 12);
        Frame(choices, selector, false);
        Frame(choices, selector, true);
        Frame(choices, selector, false);
        Frame(choices, row, false);
        Frame(choices, row, true);
        Frame(choices, row, false);
        if (!picked) throw new InvalidDataException("Clicking a PickIt rule did not select it");
        Console.WriteLine("PickIt: missing directory, empty list, reload and selecting a custom rule passed.");
    }
}
