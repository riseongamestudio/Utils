using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RiseOn.Utils.Generator;
using RiseOn.Utils.Pause.Generator;
using RiseOn.Bootstrapper.Generator;
using RiseOn.Debug.Generator;

internal static class CommonGeneratorTest {
    private const string Contracts = @"
namespace UnityEngine { public enum RuntimeInitializeLoadType { AfterAssembliesLoaded, SubsystemRegistration } public sealed class RuntimeInitializeOnLoadMethodAttribute : System.Attribute { public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType t) {} } namespace Scripting { public sealed class AlwaysLinkAssemblyAttribute : System.Attribute {} } namespace UIElements { public class VisualElement { public void Add(VisualElement x) {} } public class Label : VisualElement { public Label(string x) {} } } }
namespace UnityEditor { public sealed class InitializeOnLoadMethodAttribute : System.Attribute {} public static class EditorApplication { public static bool isPlaying; } }
namespace RiseOn.Utils { public abstract class Singleton<T> where T : class { } public interface ISingleton<T> where T : class { static void RegisterGenerated() {} } }
namespace RiseOn.Utils.Pause { public interface IGameplayPauseHandler { static void RegisterGenerated(System.Func<IGameplayPauseHandler> x) {} } public interface IAudioPauseHandler { static void RegisterGenerated(System.Func<IAudioPauseHandler> x) {} } }
namespace RiseOn.Bootstrapper { public abstract class BootStep {} public static class BootCatalog { public static void Register(string id, System.Func<BootStep> f, bool e) {} public static void RegisterStages<T>(T[] values, string[] names) where T : struct, System.Enum {} } public class BootDeclaration { public void Stages<T>() where T : struct, System.Enum {} } }
namespace RiseOn.Debug { public sealed class DebugActionAttribute : System.Attribute { public DebugActionAttribute(string x) {} } public sealed class DebugOptionAttribute : System.Attribute { public DebugOptionAttribute(string x) {} } public sealed class DebugElementAttribute : System.Attribute { public DebugElementAttribute(string x) {} } public sealed class DebugPreference<T> { public void BindGenerated(string x) {} } public struct DebugResult { public static DebugResult Success() => default; } public static class DebugCatalog { public static void RegisterGenerated(string a,string b,string c,string d,System.Func<bool,UnityEngine.UIElements.VisualElement> e,System.Func<DebugResult> f,string g,string h,string i) {} } public static class DebugWidgets { public static DebugInput<T> Input<T>(string a,string b,System.Func<System.Collections.Generic.IReadOnlyList<DebugChoice<T>>> c,bool d)=>null; public static UnityEngine.UIElements.VisualElement Action(string a,string b,System.Func<System.Threading.Tasks.Task<DebugResult>> c,System.Func<DebugResult> d,string e,bool f)=>null; public static UnityEngine.UIElements.VisualElement Option<T>(string a,System.Func<T> b,System.Action<T> c,System.Func<DebugResult> d,System.Func<System.Collections.Generic.IReadOnlyList<DebugChoice<T>>> e,float? f,float? g,bool h)=>null; } public sealed class DebugInput<T> { public UnityEngine.UIElements.VisualElement Element; public T Value; } public struct DebugChoice<T> {} }
";
    private const string Consumer = @"
using RiseOn.Utils; using RiseOn.Utils.Pause; using RiseOn.Bootstrapper; using RiseOn.Debug;
using BootBase = RiseOn.Bootstrapper.BootStep;
using BootApi = RiseOn.Bootstrapper.BootDeclaration;
using Result = RiseOn.Debug.DebugResult;
public sealed class GameSingleton : Singleton<GameSingleton>, ISingleton<GameSingleton> {}
public sealed class PauseHandler : IGameplayPauseHandler { public void X() {} }
public sealed class Boot : BootBase { }
public sealed class StageOwner { public void Add(BootApi declaration) { declaration.Stages<Stage>(); } }
public enum Stage { First, Last }
public static partial class Dev { [DebugAction(""Run"")] public static Result Run() => default; }
";
    public static int Main() {
        var refs = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")).Split(System.IO.Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path)).ToArray();
        var parse = new CSharpParseOptions(LanguageVersion.CSharp9, preprocessorSymbols: new[] { "UNITY_EDITOR", "DEBUG_TOOLS" });
        var input = CSharpCompilation.Create("AllRiseOnGenerators", new[] { CSharpSyntaxTree.ParseText(Contracts, parse), CSharpSyntaxTree.ParseText(Consumer, parse) }, refs, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var driver = CSharpGeneratorDriver.Create(new ISourceGenerator[] { new RiseOnUtilsGenerator(), new PauseGenerator(), new BootGenerator(), new DebugGenerator() }, parseOptions: parse).RunGenerators(input);
        var result = driver.GetRunResult();
        var errors = result.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
        if (errors.Length != 0) { Console.Error.WriteLine(string.Join(Environment.NewLine, errors.Select(error => error.ToString()))); return 1; }
        var generated = string.Join("\n", result.GeneratedTrees.Select(t => t.GetText().ToString()));
        foreach (var marker in new[] { "RegisterGenerated", "BootCatalog.Register", "RegisterStages", "DebugCatalog.RegisterGenerated" }) if (!generated.Contains(marker, StringComparison.Ordinal)) { Console.Error.WriteLine("missing " + marker); return 2; }
        if (generated.Contains("AlwaysLinkAssembly", StringComparison.Ordinal)) { Console.Error.WriteLine("duplicate assembly linker attribute emitted"); return 3; }
        Console.WriteLine("PASS: all four generators ran in one assembly; registrations emitted; no AlwaysLinkAssembly emitted");
        return 0;
    }
}