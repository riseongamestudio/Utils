# Kiểm pause lifetime

Reviewer thêm `com.riseon.utils.pause` vào `testables` trong manifest của project thử và cài Odin, rồi chạy Unity Test Runner EditMode và PlayMode với filter `RiseOn.Utils.Pause.Tests`.

EditMode kiểm mặc định, giá trị đã paused, các handle lồng/độc lập, Dispose lặp, reset và handle cũ, factory/transition lỗi, registration cố định và reentrancy. Reviewer cô lập state mặc định trước từng test PlayMode để không kế thừa handler do package Audio đăng ký. PlayMode kiểm lifetime đi qua các frame và reset phiên với static state còn sống. Bộ Roslyn riêng trong Generator~/Tests kiểm đăng ký sinh sẵn và analyzer.

Reviewer kiểm compile player bằng Unity cho Android/iOS; DLL Editor không được vào kết quả player. Không Odin phải chỉ còn lỗi requirements rõ ràng. Runtime native/gián đoạn của adapter thuộc pack sở hữu adapter.

[Về README chính](../README.md).