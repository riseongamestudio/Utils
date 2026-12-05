using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

internal static class RenameProgram {
    public sealed class Rename { public string From; public string To; }
    public sealed class Input { public string Name; public string[] Sources; public string[] References; public string[] Defines; }
    public sealed class Request { public string TypeName; public string TypeAssembly; public Rename[] Renames; public Input[] Assemblies; public string[] Writable; }
    public sealed class Change { public string Path; public string Before; public string After; public int ReferenceCount; }

    private static void Main(string[] args) {
        var options = new JsonSerializerOptions { IncludeFields = true };
        var request = JsonSerializer.Deserialize<Request>(File.ReadAllText(args[0]), options);
        var map = request.Renames.ToDictionary(rename => rename.From, rename => Escaped(rename.To));
        var allowed = request.Writable.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var changes = new Dictionary<string, Change>(StringComparer.OrdinalIgnoreCase);
        foreach (var input in request.Assemblies) {
            var parse = new CSharpParseOptions(LanguageVersion.Latest, documentationMode: DocumentationMode.Diagnose, preprocessorSymbols: input.Defines);
            var trees = input.Sources.Select(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path), parse, path)).ToArray();
            var compilation = CSharpCompilation.Create(input.Name, trees, input.References.Select(path => MetadataReference.CreateFromFile(path)), new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            var assembly = compilation.Assembly.Name == request.TypeAssembly ? compilation.Assembly
                : compilation.SourceModule.ReferencedAssemblySymbols.SingleOrDefault(symbol => symbol.Name == request.TypeAssembly);
            var target = assembly?.GetTypeByMetadataName(request.TypeName);
            if (target == null) continue;
            var members = target.GetMembers().Where(symbol => map.ContainsKey(symbol.Name)).ToHashSet(SymbolEqualityComparer.Default);
            foreach (var tree in trees) {
                if (!allowed.Contains(tree.FilePath)) continue;
                var model = compilation.GetSemanticModel(tree);
                var replacements = new List<(int Start, int Length, string Text)>();
                foreach (var name in tree.GetRoot().DescendantNodes(descendIntoTrivia: true).OfType<SimpleNameSyntax>()) {
                    if (name is IdentifierNameSyntax identifier && model.GetAliasInfo(identifier) != null) continue;
                    var info = model.GetSymbolInfo(name);
                    if (info.Symbol == null && info.CandidateSymbols.Any(symbol => members.Contains(symbol.OriginalDefinition))) {
                        throw new InvalidOperationException($"Cannot resolve member at {tree.FilePath}:{name.SpanStart}.");
                    }
                    if (info.Symbol == null || !members.Contains(info.Symbol.OriginalDefinition)) continue;
                    replacements.Add((name.Identifier.SpanStart, name.Identifier.Span.Length, map[info.Symbol.Name]));
                }
                if (replacements.Count == 0) continue;
                var bytes = File.ReadAllBytes(tree.FilePath);
                using var reader = new StreamReader(new MemoryStream(bytes), new UTF8Encoding(false, true), true);
                var text = reader.ReadToEnd();
                var encoding = reader.CurrentEncoding;
                var preamble = encoding.GetPreamble();
                var bom = preamble.Length > 0 && bytes.Take(preamble.Length).SequenceEqual(preamble);
                foreach (var replacement in replacements.OrderByDescending(item => item.Start)) text = text.Remove(replacement.Start, replacement.Length).Insert(replacement.Start, replacement.Text);
                var after = (bom ? preamble : Array.Empty<byte>()).Concat(encoding.GetBytes(text)).ToArray();
                var change = new Change { Path = tree.FilePath, Before = Convert.ToBase64String(bytes), After = Convert.ToBase64String(after), ReferenceCount = replacements.Count };
                if (changes.TryGetValue(tree.FilePath, out var previous) && (previous.After != change.After || previous.ReferenceCount != change.ReferenceCount)) throw new InvalidOperationException($"Conflicting compilation contexts: {tree.FilePath}.");
                changes[tree.FilePath] = change;
            }
        }
        File.WriteAllText(args[1], JsonSerializer.Serialize(new { Changes = changes.Values.OrderBy(change => change.Path).ToArray() }, options));

        static string Escaped(string name) {
            if (SyntaxFacts.GetKeywordKind(name) is not SyntaxKind.None) return "@" + name;
            if (!SyntaxFacts.IsValidIdentifier(name)) throw new ArgumentException($"Invalid C# identifier: {name}.");
            return name;
        }
    }
}