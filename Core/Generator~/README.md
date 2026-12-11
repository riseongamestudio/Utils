# Generator của Utils

Người bảo trì sửa `RiseOnUtilsGenerator.cs`, rồi build lại
`Core/Runtime/Generator/RiseOnUtilsGenerator.dll` trước khi commit. Unity nạp DLL
có nhãn `RoslynAnalyzer`; thư mục `Generator~` chứa source và kiểm thử, không vào
compilation của game.

Người bảo trì chạy từ gốc repo bằng Git Bash:

```bash
bash Core/Generator~/build.sh
```

Script dùng compiler/runtime của Unity 6000.3.19f1 và reference netstandard 2.0,
Microsoft.CodeAnalysis 4.3.0, System.Collections.Immutable 6.0.0 trong cache NuGet.
Người bảo trì chuẩn bị các package cache trước; có thể đặt `UNITY` tới thư mục
Editor khác hoặc `NUGET` tới cache package khác khi kiểm toolchain.

Người bảo trì kiểm DLL vừa build bằng Python 3.11+ và runtime/compiler đi kèm Unity,
không cần cài .NET SDK:

```text
python -I tools/test_utils_generator.py --unity-data "C:/Program Files/Unity/Hub/Editor/6000.3.19f1/Editor/Data" --workdir D:/Temp/utils-generator-checks
```

Người bảo trì truyền `--nuget-packages` nếu cache không ở `~/.nuget/packages`.
Runner dùng Roslyn 4.3.0 từ cache, ghi lệnh, exit code và log vào thư mục kiểm
ngoài repo. Kiểm gồm emission Editor/Player, nhiều key, kế thừa/generic/nested,
nhiều assembly, diagnostic Singleton/Editor pause và không sinh assembly linker attribute trùng với generator khác.

Người bảo trì chạy thêm assembly `RiseOn.Utils.Tests` bằng Unity batchmode: fixture
Singleton kiểm vòng đời, instance trùng, cache object bị hủy và hai phiên Play Mode
tắt domain reload. Compile Player Android/iOS có component tiêu thụ để kiểm đường
sinh code ngoài Editor. Dev dùng Singleton đọc [hướng dẫn](../Runtime/Singleton/README.md).
