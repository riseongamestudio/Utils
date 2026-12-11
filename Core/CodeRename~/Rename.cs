using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

internal static class RenameProgram {
    public sealed class Rename { public string From; public string To; }
    public sealed class Input { public string Name; public string[] Sources; public string[] References; public string[] Defines; }
    public sealed class Request { public string TypeName; public string TypeAssembly; public Rename[] Renames; public Input[] Assemblies; public string[] Writable; }
    public sealed class Change { public string Path; public string Before; public string After; public int ReferenceCount; }

    private static int Main(string[] args) {
        try { Execute(args); return 0; }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }

        static void Execute(string[] args) {
            Console.WriteLine("Reading rename request");
            var options = new JsonSerializerOptions { IncludeFields = true };
            var request = JsonSerializer.Deserialize<Request>(File.ReadAllText(args[0]), options);
            var map = request.Renames.ToDictionary(rename => rename.From, rename => Escape(rename.To));
            var allowed = request.Writable.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var originals = request.Writable.ToDictionary(path => path, File.ReadAllBytes, StringComparer.OrdinalIgnoreCase);
            var texts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var metadata = new Dictionary<string, PortableExecutableReference>(StringComparer.OrdinalIgnoreCase);
            var assemblyNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var edits = new Dictionary<string, Dictionary<int, (int Length, string Text)>>(StringComparer.OrdinalIgnoreCase);
            var bindings = new Dictionary<string, Dictionary<int, string>>(StringComparer.OrdinalIgnoreCase);
            var visited = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
            foreach (var input in request.Assemblies) {
                Console.WriteLine("Assembly: " + input.Name);
                var paths = input.Sources.Where(File.Exists).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
                var candidates = paths.Where(allowed.Contains).Where(path => map.Keys.Any(ReadText(path, texts).Contains)).ToArray();
                if (candidates.Length is 0) continue;
                var references = input.References.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
                if (input.Name != request.TypeAssembly && !references.OrderBy(path => Path.GetFileNameWithoutExtension(path) == request.TypeAssembly ? 0 : 1).Any(path => ReadAssemblyName(path, assemblyNames) == request.TypeAssembly)) continue;
                var basis = CSharpCompilation.Create(input.Name, references: references.Select(path => ReadReference(path, metadata)), options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
                var signature = input.Name + "\n" + string.Join("\n", paths.OrderBy(path => path, StringComparer.Ordinal)) + "\n" + string.Join("\n", references.OrderBy(path => path, StringComparer.Ordinal));
                // Files sharing a define set reuse one compilation, including Editor/Player duplicates.
                var contexts = new Dictionary<string, (string[] Defines, HashSet<string> Paths)>();
                foreach (var path in candidates) {
                    var raw = CSharpSyntaxTree.ParseText(ReadText(path, texts)).GetRoot();
                    var symbols = raw.DescendantNodes(descendIntoTrivia: true).OfType<DirectiveTriviaSyntax>()
                        .Where(node => node is IfDirectiveTriviaSyntax or ElifDirectiveTriviaSyntax)
                        .SelectMany(node => node.DescendantNodes().OfType<IdentifierNameSyntax>()).Select(node => node.Identifier.ValueText).Distinct().ToArray();
                    if (symbols.Length > 10) throw new InvalidOperationException("Too many conditional symbols to verify rename safely: " + path);
                    var baseline = input.Defines.Except(symbols).ToArray();
                    for (var mask = 0; mask < (1 << symbols.Length); mask++) {
                        var defines = baseline.Concat(symbols.Where((_, index) => (mask & (1 << index)) is not 0)).Distinct().OrderBy(symbol => symbol, StringComparer.Ordinal).ToArray();
                        var parse = Parse(defines);
                        // Text in strings, comments, or disabled branches does not need a semantic model.
                        if (!FindNames(CSharpSyntaxTree.ParseText(ReadText(path, texts), parse, path), map).Any()) continue;
                        var key = string.Join("\n", defines);
                        if (!contexts.TryGetValue(key, out var context)) contexts.Add(key, context = (defines, new HashSet<string>(StringComparer.OrdinalIgnoreCase)));
                        context.Paths.Add(path);
                    }
                }
                foreach (var pair in contexts) {
                    Console.WriteLine("Analyzing conditional context");
                    var context = pair.Value;
                    var key = signature + "\nDEFINES\n" + pair.Key;
                    if (!visited.TryGetValue(key, out var seen)) visited.Add(key, seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase));
                    var selected = context.Paths.Where(path => seen.Add(path)).ToHashSet(StringComparer.OrdinalIgnoreCase);
                    if (selected.Count is 0) continue;
                    var parse = Parse(context.Defines);
                    var trees = paths.Select(path => CSharpSyntaxTree.ParseText(ReadText(path, texts), parse, path)).ToArray();
                    var compilation = basis.AddSyntaxTrees(trees);
                    var assembly = compilation.Assembly.Name == request.TypeAssembly ? compilation.Assembly : compilation.SourceModule.ReferencedAssemblySymbols.SingleOrDefault(symbol => symbol.Name == request.TypeAssembly);
                    if (assembly == null) continue;
                    var target = assembly.GetTypeByMetadataName(request.TypeName);
                    var members = target == null ? new HashSet<ISymbol>(SymbolEqualityComparer.Default) : target.GetMembers().Where(symbol => map.ContainsKey(symbol.Name)).ToHashSet(SymbolEqualityComparer.Default);
                    foreach (var tree in trees.Where(tree => selected.Contains(tree.FilePath))) {
                        Console.WriteLine("Script: " + tree.FilePath);
                        var model = compilation.GetSemanticModel(tree);
                        foreach (var name in FindNames(tree, map)) {
                            if (name.Parent is NameEqualsSyntax) continue;
                            if (name is IdentifierNameSyntax identifier && model.GetAliasInfo(identifier) != null) continue;
                            var replacementText = FindReplacement(model, name, members, map);
                            if (!bindings.TryGetValue(tree.FilePath, out var sites)) bindings.Add(tree.FilePath, sites = new());
                            if (sites.TryGetValue(name.Identifier.SpanStart, out var binding) && binding != replacementText) throw new InvalidOperationException("Conflicting conditional binding at " + tree.FilePath + ":" + name.SpanStart);
                            sites[name.Identifier.SpanStart] = replacementText;
                            if (replacementText.Length is 0) continue;
                            if (!edits.TryGetValue(tree.FilePath, out var replacements)) edits.Add(tree.FilePath, replacements = new());
                            var replacement = (name.Identifier.Span.Length, replacementText);
                            if (replacements.TryGetValue(name.Identifier.SpanStart, out var previous) && previous != replacement) throw new InvalidOperationException("Conflicting rename at " + tree.FilePath);
                            replacements[name.Identifier.SpanStart] = replacement;
                        }
                    }
                }
            }
            var changes = new List<Change>();
            foreach (var file in edits.OrderBy(pair => pair.Key, StringComparer.Ordinal)) {
                var bytes = originals[file.Key];
                using var reader = new StreamReader(new MemoryStream(bytes), new UTF8Encoding(false, true), true);
                var text = reader.ReadToEnd(); var encoding = reader.CurrentEncoding; var preamble = encoding.GetPreamble();
                var bom = preamble.Length > 0 && bytes.Take(preamble.Length).SequenceEqual(preamble);
                foreach (var edit in file.Value.OrderByDescending(pair => pair.Key)) text = text.Remove(edit.Key, edit.Value.Length).Insert(edit.Key, edit.Value.Text);
                var after = (bom ? preamble : Array.Empty<byte>()).Concat(encoding.GetBytes(text)).ToArray();
                changes.Add(new Change { Path = file.Key, Before = Convert.ToBase64String(bytes), After = Convert.ToBase64String(after), ReferenceCount = file.Value.Count });
            }
            Console.WriteLine("Writing rename response");
            File.WriteAllText(args[1], JsonSerializer.Serialize(new { Changes = changes }, options));

            static string ReadText(string path, Dictionary<string, string> texts) {
                if (!texts.TryGetValue(path, out var text)) texts.Add(path, text = File.ReadAllText(path));
                return text;
            }
            static PortableExecutableReference ReadReference(string path, Dictionary<string, PortableExecutableReference> metadata) {
                // Keep Roslyn's file-backed metadata; CreateFromFile on MetadataReference copies the entire PE image.
                if (!metadata.TryGetValue(path, out var reference)) metadata.Add(path, reference = AssemblyMetadata.CreateFromFile(path).GetReference(filePath: path));
                return reference;
            }
            static string ReadAssemblyName(string path, Dictionary<string, string> assemblyNames) {
                if (!assemblyNames.TryGetValue(path, out var name)) {
                    using var stream = File.OpenRead(path);
                    using var image = new PEReader(stream, PEStreamOptions.PrefetchMetadata);
                    var reader = image.GetMetadataReader();
                    assemblyNames.Add(path, name = reader.GetString(reader.GetAssemblyDefinition().Name));
                }
                return name;
            }
            static IEnumerable<SimpleNameSyntax> FindNames(SyntaxTree tree, IReadOnlyDictionary<string, string> map) {
                return tree.GetRoot().DescendantNodes(descendIntoTrivia: true).OfType<SimpleNameSyntax>().Where(name => map.ContainsKey(name.Identifier.ValueText));
            }
            static CSharpParseOptions Parse(IEnumerable<string> defines) {
                return new CSharpParseOptions(LanguageVersion.Latest, documentationMode: DocumentationMode.Diagnose, preprocessorSymbols: defines);
            }
            static string Escape(string name) {
                if (SyntaxFacts.GetKeywordKind(name) is not SyntaxKind.None) return "@" + name;
                if (!SyntaxFacts.IsValidIdentifier(name)) throw new ArgumentException("Invalid C# identifier: " + name);
                return name;
            }
            static string FindReplacement(SemanticModel model, SimpleNameSyntax name, HashSet<ISymbol> members, IReadOnlyDictionary<string, string> map) {
                var info = model.GetSymbolInfo(name);
                if (info.Symbol != null) return members.Contains(info.Symbol.OriginalDefinition) ? map[info.Symbol.Name] : "";
                // A valid nameof can bind to a whole overload group instead of one symbol.
                if (info.CandidateReason is CandidateReason.MemberGroup && info.CandidateSymbols.Length > 0) {
                    var invocation = name.Ancestors().OfType<InvocationExpressionSyntax>().FirstOrDefault();
                    if (invocation != null && model.GetOperation(invocation) is Microsoft.CodeAnalysis.Operations.INameOfOperation operation
                        && operation.ConstantValue.HasValue && !model.GetDiagnostics(invocation.Span).Any(diagnostic => diagnostic.Severity is DiagnosticSeverity.Error)) {
                        var replacements = info.CandidateSymbols.Select(symbol => members.Contains(symbol.OriginalDefinition) ? map[symbol.Name] : "").Distinct().ToArray();
                        if (replacements.Length is 1) return replacements[0];
                    }
                }
                throw new InvalidOperationException("Cannot prove rename binding at " + name.SyntaxTree.FilePath + ":" + name.SpanStart + ". Resolve this source before refactoring.");
            }
        }
    }

}