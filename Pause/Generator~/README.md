# Generator và analyzer

Người bảo trì dùng .NET SDK **8.0.408**, Roslyn **4.3.1**. Reviewer chạy trong thư mục này:

```powershell
dotnet restore RiseOn.Utils.Pause.Generator.csproj --locked-mode
../tools~/build-generator.ps1 -Check
dotnet restore Tests/GeneratorChecks.csproj --locked-mode
dotnet run --project Tests/GeneratorChecks.csproj -c Release --no-restore
```

Người sửa generator chạy script bỏ `-Check` để cập nhật DLL rồi commit DLL cùng source và lock files. CI build deterministic bằng PathMap cố định và so SHA256 với DLL; bộ check chạy generator/analyzer bằng Roslyn, có kiểm code sinh biên dịch được. SDK được ghim trong global.json.

| Mã | Người đọc và cách xử lý |
|---|---|
| PAUSE001 | Dev đổi hiện thực thành lớp top-level, concrete, không generic, constructor không tham số public/internal, không required members |
| PAUSE002 | Dev chỉ giữ một hiện thực mỗi seam, kể cả assembly khác |
| PAUSE003 | Dev implement trực tiếp seam thay vì tạo interface dẫn xuất |
| PAUSE004 | Dev dùng handle thay ghi trực tiếp Time.timeScale/AudioListener.pause; slow motion có chủ đích dùng pragma cục bộ kèm lý do |
| PAUSE005 | Dev bỏ đăng ký thủ công; generator tự sinh registration |

Place the implementation in a runtime assembly. Registration is generated at AfterAssembliesLoaded after the SubsystemRegistration reset and before BeforeSceneLoad; Unity 6000.3 retains this hook at Minimal and Low stripping in a runtime assembly that no scene references, so the generator does not insert an assembly attribute. Editor TypeCache rejects project-wide duplicates before Play/build; runtime does not scan or reflect for implementations. Registration does not create an instance until the first request.

[Về README chính](../README.md).
