# Linked generator checks

Maintainers run the linked-pack checks against explicit commits from Utils,
Bootstrapper, Debug, and Achievement. Resolve and record all four commits before
starting a gate. The runner snapshots both the test harness and package inputs
from those commits; it never substitutes the current working tree.

`test_common_generator.py` defaults to the packaged analyzer DLLs. Run it again
with `--mode source` to cover the corresponding sources. Both modes compile,
emit, and execute the generated consumer assemblies for all 15 generator
combinations, in Editor and Player configurations, with and without a
consumer-owned `AlwaysLinkAssembly`. Exact registration counts must match for
Singleton, Editor pause, both Pause seams, Boot steps/stages, and Debug actions.
Negative controls prove that invalid code, duplicate linker attributes, and
missing registrations fail the gate. Reflection is used only in this test host
to invoke Unity's attributed callbacks; it is not added to package runtime code.

```text
python tools/test_common_generator.py --utils-root <Utils> --utils-ref <sha> --bootstrapper-root <Bootstrapper> --bootstrapper-ref <sha> --debug-root <Debug> --debug-ref <sha> --achievement-root <Achievement> --achievement-ref <sha> --tooling-root <UPM> --receipt <receipt.json> --log <output.log>
```

The compiler/runtime are supplied by Unity; `--unity-data` and
`--nuget-packages` select their paths. The UPM checkout supplies `dotnet_env`
and the user-wide state guard. Each receipt records resolved commits, analyzer
and harness hashes, compiler/process exit codes, mode, and guard results.
The generated-assembly checks complement the actual Unity IL2CPP stripping probe;
they do not claim to run UnityLinker or a Player.

`test_pack_contract.py` checks the same commits against the base revision for
each repository. It parses package metadata as JSON and URLs with `urlparse`,
checks C# bytes from Git, and parses Markdown before checking newly added prose.
Old documentation and unrelated working-tree edits are outside its change set.

```text
python tools/test_pack_contract.py --projects-root <Projects> --utils-base <sha> --utils-ref <sha> --bootstrapper-base <sha> --bootstrapper-ref <sha> --debug-base <sha> --debug-ref <sha> --achievement-base <sha> --achievement-ref <sha> --receipt <contract.json>
python -B -m unittest discover -s tools -p test_pack_contract_checks.py
python -B -m unittest discover -s tools -p test_common_generator_runner.py
```

The prose check is a targeted regression guard for newly introduced Vietnamese
text, not a general language classifier. Reviewers still assess English wording.
Per-pack generator suites and full Unity fixtures remain part of verification.
