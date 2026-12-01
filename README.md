# HikBarCodeReaderDemo

海康 MVDAlgorithmSDK 条码 / 二维码识别 Demo（.NET Framework 4.7.2 WinForms）。

## 构建

首次构建需还原 NuGet 包（Fody / Costura.Fody）：

```
msbuild HikBarCodeReaderDemo.csproj /t:Restore
msbuild HikBarCodeReaderDemo.sln /p:Configuration=Debug /p:Platform="Any CPU"
```

或在 Visual Studio 2022 中直接打开 `HikBarCodeReaderDemo.sln` 构建。

## 单文件发布

.NET Framework 4.7.2 不支持 .NET Core 的 `PublishSingleFile`，本项目用 Costura.Fody 在编译期把所有托管依赖嵌入主 exe：

```
.\publish.ps1                    # AnyCPU
.\publish.ps1 -Platform x64      # 指定平台：AnyCPU / x86 / x64 / ARM64
```

产物：`publish\<Platform>\HikBarCodeReaderDemo.exe`（单个文件，约 420 KB）。

运行环境要求：已安装海康 MVDAlgorithmSDK / VisionMaster（提供原生 DLL 并加入 PATH），并插入硬件加密狗。
