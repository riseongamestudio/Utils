using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using RiseOn.Utils.Editor;
using UnityEditor;

namespace RiseOn.Utils.Tests {
    public class CodeRenameProcessTests {
        private string folder;
        private string dotnet;
        private string child;
        private string release;

        [OneTimeSetUp]
        public void CompileChild() {
            folder = Path.Combine(Path.GetTempPath(), "RiseOn.CodeRename.Tests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            var data = EditorApplication.applicationContentsPath;
            var runtime = Path.Combine(data, "NetCoreRuntime");
            dotnet = Path.Combine(runtime, UnityEngine.Application.platform is UnityEngine.RuntimePlatform.WindowsEditor ? "dotnet.exe" : "dotnet");
            var compiler = Path.Combine(data, "DotNetSdkRoslyn");
            var framework = Directory.GetDirectories(Path.Combine(runtime, "shared/Microsoft.NETCore.App")).Single();
            child = Path.Combine(folder, "Child.dll");
            var source = Path.Combine(folder, "Child.cs");
            File.WriteAllText(source, @"using System;
using System.IO;
using System.Threading;
internal static class Child {
    private static int Main(string[] args) {
        try {
            if (args[1] == ""gc"") return System.Runtime.GCSettings.IsServerGC ? 1 : 0;
            Console.WriteLine(""child output"");
            Console.Error.WriteLine(""child error"");
            File.WriteAllText(args[0] + "".ready"", ""ready"");
            while (!File.Exists(args[0])) Thread.Sleep(10);
            return int.Parse(args[1]);
        } catch (Exception exception) {
            Console.Error.WriteLine(exception);
            return 99;
        }
    }
}");
            var response = Path.Combine(folder, "build.rsp");
            File.WriteAllLines(response, new[] { "-nologo", "-nostdlib", "-target:exe", "-out:" + Quote(child), Quote(source) }
                .Concat(new[] { "System.Private.CoreLib.dll", "System.Runtime.dll", "System.Console.dll", "System.Threading.Thread.dll" }
                    .Select(name => "-reference:" + Quote(Path.Combine(framework, name)))));
            using var process = Process.Start(new ProcessStartInfo(dotnet, "exec " + Quote(Path.Combine(compiler, "csc.dll")) + " @" + Quote(response)) {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true
            });
            var output = process.StandardOutput.ReadToEndAsync();
            var error = process.StandardError.ReadToEndAsync();
            if (!process.WaitForExit(30000)) {
                process.Kill();
                process.WaitForExit();
                Assert.Fail("Child fixture compilation timed out.");
            }
            Assert.That(process.ExitCode, Is.EqualTo(0), output.GetAwaiter().GetResult() + error.GetAwaiter().GetResult());
            File.Copy(Path.Combine(compiler, "csc.runtimeconfig.json"), Path.Combine(folder, "Child.runtimeconfig.json"));
        }

        [SetUp]
        public void PrepareChild() {
            release = Path.Combine(folder, Guid.NewGuid().ToString("N"));
        }

        [OneTimeTearDown]
        public void DeleteChild() {
            if (folder != null && Directory.Exists(folder)) Directory.Delete(folder, true);
        }

        [TestCase(0)]
        [TestCase(7)]
        public void NormalExitReadsTheActualResult(int exitCode) {
            File.WriteAllText(release, "exit");
            AssertResult(exitCode, () => CodeRename.Run(dotnet, Arguments(exitCode), 10000));
        }

        [TestCase(0)]
        [TestCase(7)]
        public void ExitBetweenTimeoutAndRealKillReadsTheActualResult(int exitCode) {
            bool attempted = false;
            AssertResult(exitCode, () => CodeRename.Run(dotnet, Arguments(exitCode), 1, process => {
                attempted = true;
                Release(process);
                process.Kill();
            }));
            Assert.That(attempted, Is.True, "The timeout must reach Kill while the child is alive.");
        }

        [TestCase(false, 0)]
        [TestCase(true, 0)]
        [TestCase(false, 7)]
        [TestCase(true, 7)]
        public void ExitRacingWithEitherTerminationErrorReadsTheActualResult(bool win32, int exitCode) {
            bool attempted = false;
            AssertResult(exitCode, () => CodeRename.Run(dotnet, Arguments(exitCode), 1, process => {
                attempted = true;
                Release(process);
                throw TerminationError(win32);
            }));
            Assert.That(attempted, Is.True);
        }

        [Test]
        public void ChildRunsWithWorkstationGcDespiteServerGcConfig() {
            Assert.DoesNotThrow(() => CodeRename.Run(dotnet, Quote(child) + " " + Quote(release) + " gc", 10000));
        }

        [Test]
        public void HangingChildIsKilledAndReapedBeforeTimeout() {
            int pid = 0;
            var exception = Assert.Throws<TimeoutException>(() => CodeRename.Run(dotnet, Arguments(0), 1, process => {
                pid = process.Id;
                Assert.That(SpinWait.SpinUntil(() => File.Exists(release + ".ready"), 10000), Is.True);
                process.Kill();
            }));
            Assert.That(exception.InnerException, Is.Null);
            Assert.That(pid, Is.Not.EqualTo(0));
            try {
                using var childProcess = Process.GetProcessById(pid);
                Assert.That(childProcess.HasExited, Is.True, "The child must be reaped before Run reports its timeout.");
            } catch (ArgumentException) { }
        }

        [Test]
        public void HangingChildUsesDefaultTermination() {
            Assert.Throws<TimeoutException>(() => CodeRename.Run(dotnet, Arguments(0), 100));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FailedKillKeepsTheTerminationErrorInsideTimeout(bool win32) {
            var failure = TerminationError(win32);
            int pid = 0;
            try {
                var exception = Assert.Throws<TimeoutException>(() => CodeRename.Run(dotnet, Arguments(0), 1, process => {
                    pid = process.Id;
                    throw failure;
                }));
                Assert.That(pid, Is.Not.EqualTo(0));
                Assert.That(exception.InnerException, Is.SameAs(failure));
                using var childProcess = Process.GetProcessById(pid);
                Assert.That(childProcess.HasExited, Is.False);
            } finally {
                // The simulated permission failure leaves cleanup to the test owner.
                if (pid is not 0) {
                    using var childProcess = Process.GetProcessById(pid);
                    if (!childProcess.HasExited) childProcess.Kill();
                    childProcess.WaitForExit();
                }
            }
        }

        private string Arguments(int exitCode) {
            return Quote(child) + " " + Quote(release) + " " + exitCode;
        }

        private void Release(Process process) {
            File.WriteAllText(release, "exit");
            Assert.That(process.WaitForExit(10000), Is.True, "The child must exit between the expired wait and Kill.");
        }

        private static Exception TerminationError(bool win32) {
            return win32 ? new Win32Exception(5, "Termination denied by test.") : new InvalidOperationException("Child exit raced with Kill.");
        }

        private static void AssertResult(int exitCode, TestDelegate run) {
            if (exitCode is 0) Assert.DoesNotThrow(run);
            else {
                var exception = Assert.Throws<InvalidOperationException>(run);
                Assert.That(exception.Message, Does.Contain("CodeRename failed (" + exitCode + ")"));
                Assert.That(exception.Message, Does.Contain("child output"));
                Assert.That(exception.Message, Does.Contain("child error"));
            }
        }

        private static string Quote(string value) {
            return "\"" + value + "\"";
        }
    }

    public enum CodeRenameCountFixture { Original = 1 }

    public sealed class CodeRenameCountTests {
        [TestCase(false)]
        [TestCase(true)]
        public void CountsMatchEveryRewrittenSiteIncludingCref(bool cref) {
            var folder = "Assets/CodeRenameCounts_" + Guid.NewGuid().ToString("N");
            AssetDatabase.CreateFolder("Assets", Path.GetFileName(folder));
            EditorApplication.LockReloadAssemblies();
            try {
                File.WriteAllText(folder + "/Counts.asmdef", "{\"name\":\"CodeRenameCounts\",\"references\":[\"RiseOn.Utils.Tests\"],\"includePlatforms\":[\"Editor\"],\"optionalUnityReferences\":[\"TestAssemblies\"]}");
                var first = folder + "/First.cs";
                var second = folder + "/Second.cs";
                var documentation = cref ? "/// <summary><see cref=\"CodeRenameCountFixture.Original\"/> <see cref=\"CodeRenameCountFixture.Original\"/></summary>\n" : "";
                var source = "using RiseOn.Utils.Tests;\n" + documentation + "internal static class First { const CodeRenameCountFixture A = CodeRenameCountFixture.Original; const CodeRenameCountFixture B = CodeRenameCountFixture.Original; const string Comment = \"CodeRenameCountFixture.Original\"; }";
                File.WriteAllText(first, source);
                File.WriteAllText(second, "using RiseOn.Utils.Tests; internal static class Second { const CodeRenameCountFixture A = CodeRenameCountFixture.Original; }");
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                var paths = new[] { first, second }.Select(Path.GetFullPath).ToArray();
                var before = paths.ToDictionary(path => path, File.ReadAllBytes);
                var metas = paths.ToDictionary(path => path, path => File.ReadAllBytes(path + ".meta"));
                var plan = CodeRename.Preview(typeof(CodeRenameCountFixture), new[] { ("Original", "Renamed") });
                Assert.That(plan.Paths, Is.EquivalentTo(paths));
                Assert.That(plan.ReferenceCounts[paths[0]], Is.EqualTo(cref ? 4 : 2));
                Assert.That(plan.ReferenceCounts[paths[1]], Is.EqualTo(1));
                Assert.That(plan.TotalReferences, Is.EqualTo(cref ? 5 : 3));
                foreach (var path in paths) Assert.That(File.ReadAllBytes(path), Is.EqualTo(before[path]), "Preview writes no script");
                Assert.That(CodeRename.Apply(plan), Is.EquivalentTo(paths));
                Assert.That(File.ReadAllText(first), Is.EqualTo(source.Replace("Fixture.Original", "Fixture.Renamed").Replace("const string Comment = \"CodeRenameCountFixture.Renamed\"", "const string Comment = \"CodeRenameCountFixture.Original\"")));
                Assert.That(File.ReadAllText(second), Does.Contain("Fixture.Renamed"));
                foreach (var path in paths) Assert.That(File.ReadAllBytes(path + ".meta"), Is.EqualTo(metas[path]));
            } finally {
                AssetDatabase.DeleteAsset(folder);
                EditorApplication.UnlockReloadAssemblies();
            }
        }

        [Test]
        public void EmptyPreviewHasZeroCounts() {
            var plan = CodeRename.Preview(typeof(CodeRenameCountFixture), Array.Empty<(string, string)>());
            Assert.That(plan.Paths, Is.Empty);
            Assert.That(plan.ReferenceCounts, Is.Empty);
            Assert.That(plan.TotalReferences, Is.Zero);
        }
    }
}