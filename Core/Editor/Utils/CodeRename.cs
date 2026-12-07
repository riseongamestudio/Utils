using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEditor.PackageManager;
using UnityEngine;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace RiseOn.Utils.Editor {
    /// <summary>Previews symbol-bound member renames, then applies only the files reviewed in that preview.</summary>
    public static class CodeRename {
        /// <summary>A frozen preview; Paths lists every file Apply may write.</summary>
        public sealed class Plan {
            private readonly Change[] changes;
            public IReadOnlyList<string> Paths { get; }
            /// <summary>Number of symbol-bound reference sites rewritten in each file in Paths.</summary>
            public IReadOnlyDictionary<string, int> ReferenceCounts { get; }
            /// <summary>Total number of rewritten reference sites, including XML cref.</summary>
            public int TotalReferences { get; }
            internal Plan(Change[] changes) {
                this.changes = changes;
                Paths = Array.AsReadOnly(changes.Select(change => change.Path).ToArray());
                ReferenceCounts = new System.Collections.ObjectModel.ReadOnlyDictionary<string, int>(changes.ToDictionary(change => change.Path, change => change.ReferenceCount));
                TotalReferences = changes.Sum(change => change.ReferenceCount);
            }
            internal Change[] Changes => changes;
        }

        [Serializable] internal sealed class Change {
            public string Path;
            public string Before;
            public string After;
            public int ReferenceCount;
        }
        [Serializable] private sealed class Response { public Change[] Changes; }
        [Serializable] private sealed class Rename { public string From; public string To; }
        [Serializable] private sealed class Input {
            public string Name;
            public string[] Sources;
            public string[] References;
            public string[] Defines;
        }
        [Serializable] private sealed class Request {
            public string TypeName;
            public string TypeAssembly;
            public Rename[] Renames;
            public Input[] Assemblies;
            public string[] Writable;
        }

        /// <summary>
        /// Finds references by symbol identity, including XML cref; ordinary comments, strings and other types stay untouched.<br/>
        /// A constructed generic type selects the definition and all its constructions.<br/>
        /// Call before regenerating the type, show Paths and ReferenceCounts, then offer Apply as a separate action.<br/>
        /// Uses Unity's bundled Roslyn in a separate process; failure aborts the preview without writing project scripts.
        /// </summary>
        public static Plan Preview(Type type, IReadOnlyCollection<(string From, string To)> renames) {
            if (type == null) throw new ArgumentNullException(nameof(type));
            if (renames == null) throw new ArgumentNullException(nameof(renames));
            if (renames.Count == 0) return new Plan(Array.Empty<Change>());

            var writable = Scripts().Select(Path.GetFullPath).ToArray();
            var request = new Request {
                TypeName = (type.IsGenericType ? type.GetGenericTypeDefinition() : type).FullName,
                TypeAssembly = type.Assembly.GetName().Name,
                Renames = renames.Select(rename => new Rename { From = rename.From, To = rename.To }).ToArray(),
                Writable = writable,
                Assemblies = CompilationPipeline.GetAssemblies(AssembliesType.Editor).Select(assembly => new Input {
                    Name = assembly.name,
                    Sources = assembly.sourceFiles.Select(Path.GetFullPath).ToArray(),
                    References = assembly.allReferences.Select(Path.GetFullPath).Where(File.Exists).Distinct().ToArray(),
                    Defines = assembly.defines
                }).ToArray()
            };
            var folder = Path.GetFullPath("Library/RiseOn/CodeRename");
            Directory.CreateDirectory(folder);
            var data = EditorApplication.applicationContentsPath;
            var compiler = Path.Combine(data, "DotNetSdkRoslyn");
            var runtime = Path.Combine(data, "NetCoreRuntime");
            var dotnet = Path.Combine(runtime, Application.platform is RuntimePlatform.WindowsEditor ? "dotnet.exe" : "dotnet");
            var source = Path.Combine(PackageInfo.FindForAssembly(typeof(CodeRename).Assembly).resolvedPath, "CodeRename~/Rename.cs");
            var executable = Path.Combine(folder, "Rename.dll");
            var framework = Directory.GetDirectories(Path.Combine(runtime, "shared/Microsoft.NETCore.App")).Single();
            var references = Directory.GetFiles(framework, "*.dll").Where(Managed).Concat(new[] { Path.Combine(compiler, "Microsoft.CodeAnalysis.dll"), Path.Combine(compiler, "Microsoft.CodeAnalysis.CSharp.dll") });
            var response = Path.Combine(folder, "build.rsp");
            File.WriteAllLines(response, new[] { "-nologo", "-nostdlib", "-target:exe", "-out:" + Quote(executable), Quote(source) }.Concat(references.Select(path => "-reference:" + Quote(path))));
            Run(dotnet, "exec " + Quote(Path.Combine(compiler, "csc.dll")) + " @" + Quote(response));
            foreach (var name in new[] { "Microsoft.CodeAnalysis.dll", "Microsoft.CodeAnalysis.CSharp.dll", "System.Collections.Immutable.dll", "System.Reflection.Metadata.dll" }) {
                var dependency = Path.Combine(compiler, name);
                if (File.Exists(dependency)) File.Copy(dependency, Path.Combine(folder, name), true);
            }
            File.Copy(Path.Combine(compiler, "csc.runtimeconfig.json"), Path.Combine(folder, "Rename.runtimeconfig.json"), true);
            var input = Path.Combine(folder, "request.json");
            var output = Path.Combine(folder, "response.json");
            File.WriteAllText(input, JsonUtility.ToJson(request));
            Run(dotnet, Quote(executable) + " " + Quote(input) + " " + Quote(output));
            var result = JsonUtility.FromJson<Response>(File.ReadAllText(output));
            if (result?.Changes == null) throw new InvalidOperationException("CodeRename returned no preview.");
            return new Plan(result.Changes);

            // ReadyToRun framework assemblies cannot all be inspected by the Editor's Mono loader.
            static bool Managed(string path) {
                using var stream = File.OpenRead(path);
                using var reader = new BinaryReader(stream);
                stream.Position = 0x3c;
                var pe = reader.ReadUInt32();
                stream.Position = pe;
                if (reader.ReadUInt32() != 0x00004550) return false;
                stream.Position = pe + 24;
                var magic = reader.ReadUInt16();
                if (magic is not (0x10b or 0x20b)) return false;
                stream.Position = pe + 24 + (magic is 0x20b ? 112 : 96) + 14 * 8;
                return reader.ReadUInt32() != 0;
            }

            static string Quote(string value) {
                if (value.Contains('"') || value.Contains('\n') || value.Contains('\r')) throw new ArgumentException("Invalid process path.", nameof(value));
                return "\"" + value + "\"";
            }
        }

        internal static void Run(string executable, string arguments, int timeoutMilliseconds = 60000, Action<Process> terminate = null) {
            using var process = Process.Start(new ProcessStartInfo(executable, arguments) {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true,
                // csc.runtimeconfig.json turns on server GC: one heap per core, several GiB for a one-shot tool.
                Environment = { ["DOTNET_gcServer"] = "0" }
            });
            var output = process.StandardOutput.ReadToEndAsync();
            var error = process.StandardError.ReadToEndAsync();
            if (!process.WaitForExit(timeoutMilliseconds) && Terminate(process, terminate)) {
                throw new TimeoutException($"CodeRename compiler process exceeded {timeoutMilliseconds / 1000d} seconds.");
            }
            process.WaitForExit();
            if (process.ExitCode is not 0) throw new InvalidOperationException($"CodeRename failed ({process.ExitCode}): {output.GetAwaiter().GetResult()} {error.GetAwaiter().GetResult()}");

            static bool Terminate(Process process, Action<Process> terminate) {
                if (process.HasExited) return false;
                try {
                    if (terminate == null) process.Kill();
                    else terminate(process);
                } catch (Exception exception) {
                    // Kill can race with a normal exit on both Mono and Windows.
                    if (process.HasExited) return false;
                    throw new TimeoutException("CodeRename compiler process timed out and could not be terminated.", exception);
                }
                process.WaitForExit();
                return true;
            }
        }

        /// <summary>Writes the reviewed preview only if every original file still matches; returns the written paths.</summary>
        public static List<string> Apply(Plan plan) {
            if (plan == null) throw new ArgumentNullException(nameof(plan));
            var allowed = Scripts().Select(Path.GetFullPath).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var change in plan.Changes) {
                if (!allowed.Contains(change.Path) || !File.Exists(change.Path) || Convert.ToBase64String(File.ReadAllBytes(change.Path)) != change.Before) {
                    throw new InvalidOperationException($"CodeRename preview is stale: {change.Path}. Preview again before applying.");
                }
            }
            foreach (var change in plan.Changes) File.WriteAllBytes(change.Path, Convert.FromBase64String(change.After));
            return plan.Paths.ToList();
        }

        private static IEnumerable<string> Scripts() {
            var roots = new List<string> { "Assets" };
            roots.AddRange(PackageInfo.GetAllRegisteredPackages().Where(package => package.source is PackageSource.Embedded).Select(package => package.resolvedPath));
            return roots.Where(Directory.Exists).SelectMany(root => Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories));
        }
    }
}