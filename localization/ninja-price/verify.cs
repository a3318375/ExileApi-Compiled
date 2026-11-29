#:property PublishAot=false
using System.Reflection;

var plugin = Assembly.LoadFrom(Path.GetFullPath(args[0]));
var lookup = plugin.GetType("Ninja_Price.Main.GroundUniqueNames", true)!
    .GetMethod("ForDisplay", BindingFlags.Public | BindingFlags.Static)!
    .CreateDelegate<Func<string, string>>();

foreach (var (source, expected) in new[] {
    ("Perandus Blazon", "普兰德斯之印"),
    ("Mageblood", "法师之血"),
    ("Headhunter", "猎首"),
    ("Replica Headhunter", "猎首【仿品】"),
    ("Kaom’s Heart ", "冈姆的壮志"),
    ("An unknown unique ", "An unknown unique "),
    ("普兰德斯之印", "普兰德斯之印"),
})
{
    if (lookup(source) != expected) throw new InvalidDataException(source);
}
Console.WriteLine("Verified Chinese ground names, replicas, and fallback in the packaged plugin.");
