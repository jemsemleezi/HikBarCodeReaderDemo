# HikBarCodeReaderDemo

.NET Framework 4.7.2 WinForms 应用，使用海康 MVDAlgorithmSDK (v4.2.1.4) 进行条码/二维码识别。

## 环境要求

- Visual Studio 2022
- .NET Framework 4.7.2 SDK
- 海康 MVDAlgorithmSDK 已安装在 `C:\Program Files (x86)\MVDAlgorithmSDK\`
- 硬件加密狗（启动时检测，错误码 0x80100015）
- 需要管理员权限（`app.manifest` 中 `requireAdministrator`）

## 版本号

当前版本：**1.0.1**

格式：`大版本.功能版本.修复版本`

| 段 | 含义 | 递增时机 |
|---|---|---|
| 大版本 | 主版本 | 不兼容的重大变更（架构重构、接口/配置格式不兼容） |
| 功能版本 | 功能版本 | 新增功能 |
| 修复版本 | 修复版本 | 修复缺陷 |

- 版本号唯一来源：`Properties\AssemblyInfo.cs` 的 `AssemblyVersion`（当前 `1.0.1.0`，第 4 段固定为 0，不参与显示）
- 标题栏与启动日志中的版本号由 `AppInfo.Version` 从程序集版本自动读取，不需要单独维护
- 每次修改版本号时，同步更新本节“当前版本”

## SDK 文档

算子 SDK 开发指南位置（.NET 版本）：
```
C:\Program Files (x86)\MVDAlgorithmSDK\Documentations\算子SDK Windows SDK开发指南V4.2.1（.NET版本）.chm
```

## 构建

```
msbuild HikBarCodeReaderDemo.csproj /t:Restore
msbuild HikBarCodeReaderDemo.sln /p:Configuration=Debug /p:Platform="Any CPU"
```
或在 VS 中直接打开 `.sln` 构建（首次打开会自动还原 NuGet 包）。支持平台：AnyCPU / x86 / x64 / ARM64。

首次构建必须先还原 NuGet 包（`Fody` / `Costura.Fody`，用于单文件打包），否则会报找不到 Fody 任务。

## 单文件发布

.NET Framework 4.7.2 **不支持** .NET Core 的 `PublishSingleFile`。这里的单文件由 `Costura.Fody` 在编译期把所有 CopyLocal 托管程序集（海康 SDK 的 .Net 封装、`VM.*.dll`、`Interop.*.dll` 等）压缩嵌入主 exe 实现。

```
.\publish.ps1                 # AnyCPU
.\publish.ps1 -Platform x64   # 指定平台
```

等价手动命令：

```
msbuild HikBarCodeReaderDemo.csproj /t:Restore /p:Configuration=Release /p:Platform=AnyCPU
msbuild HikBarCodeReaderDemo.csproj /t:PublishSingleFile /p:Configuration=Release /p:Platform=AnyCPU
```

产物：`publish\<Platform>\HikBarCodeReaderDemo.exe`（约 420 KB），目录内只有这一个文件。

注意事项：
- 只支持 `Release`；`Debug` 调用 `PublishSingleFile` 会直接报错
- 嵌入的是**托管**程序集；原生 DLL（`MVD_Algorithm.dll` 等）仍由已安装的 SDK / VisionMaster 通过 PATH 提供，目标机器必须安装 SDK 并有加密狗
- 目标机器若 GAC 中存在**完全相同版本**的 SDK 程序集，CLR 会优先用 GAC 版本（内嵌副本作为 `AssemblyResolve` 兜底）
- `.exe.config` 不随单文件发布（仅含 `supportedRuntime`，已验证可省略）；首次运行会在 exe 同目录生成 `HikBarCodeReaderConfig.xml`
- `FodyWeavers.xml` 控制 Costura 行为，`IncludeDebugSymbols="false"` 表示不嵌入 pdb

## 架构

| 文件 | 职责 |
|---|---|
| `Program.cs` | 入口，加密狗检测，全局异常处理 |
| `AppInfo.cs` | 版本号（读自程序集版本）+ 主窗体标题栏文本 |
| `MainForm.cs` | 主界面：图像加载、ROI 选择、识别结果显示、快捷键 |
| `CodeReaderService.cs` | 封装 C1D / C2D / CNN 三种识别算法 |
| `ConfigForm.cs` | CNN 参数配置 UI |
| `PreprocessingForm.cs` | 图像预处理交互预览 UI |
| `ImagePreprocessor.cs` | 预处理管线（ColorConvert→Scale→Enhance→Filter→Sharpen→Morphology→Invert→Binary） |
| `ImageHelper.cs` | Bitmap ↔ CMvdImage 转换 |
| `ConfigManager.cs` | 线程安全 XML 配置读写（`HikBarCodeReaderConfig.xml`） |
| `CNNCodeReaderConfig.cs` | `CNNCodeReaderConfig` + 全局 `AppConfig` |
| `RecognitionResult.cs` | C1D/C2D/CNN 三种结果 DTO |
| `PreprocessingConfig.cs` | 预处理参数配置模型（启用开关、阈值、核大小等） |
| `ILogger.cs` / `LogHelper.cs` | 日志接口 + RichTextBox 彩色输出 |
| `FodyWeavers.xml` | Costura.Fody 单文件嵌入配置 |
| `publish.ps1` | 单文件发布脚本（还原 → Release 构建 → 输出到 `publish\`） |

## 识别流程

```
图像加载 → 可选预处理 → 可选 ROI → CodeReaderService.Recognize()
                                    ├── CNN 模式 → CNNCodeReaderTool
                                    └── C1D/C2D 模式 → C1DCodeReaderTool → 失败则回退 C2DCodeReaderTool
```

## 预处理管线顺序

完整预处理管线顺序（在 `ImagePreprocessor.Preprocess()` 中按步骤顺序执行）：

```
ColorConvert → Scale → Enhance(Gamma/Contrast/Brightness) → Filter → Sharpen → Morphology → Invert → Binary
```

每个步骤通过 `PreprocessingConfig` 中的 `Enable*` 开关控制是否执行。

## 快捷键

- `Ctrl+O` 打开图片
- `Delete` 清除图片
- `F5` 重新识别
- `F1` 帮助

## 关键注意事项

- 所有 `CMvdImage` 对象使用后必须 `Dispose()`，否则内存泄漏
- 使用 `ImagePreprocessor.SafeDispose()` 释放 SDK 对象（自动调用 `Dispose()` + `GC.SuppressFinalize()`）
- 释放 SDK 工具前先调 `SuppressToolResultFinalizers(tool)`，防止工具结果对象 finalizer 二次释放 COM 对象
- 所有 SDK 工具运行在 Mono8 图像上（自动从 RGB24 转换）
- ROI 使用 `CMvdRectangleF(centerX, centerY, width, height)`，可设置 `Angle` 属性
- 配置 XML 文件生成在可执行文件同目录下的 `HikBarCodeReaderConfig.xml`
- CNN 模式性能配置在 `ConfigForm` 中调整，默认超时 5000ms
- 如果修改了 `CNNCodeReaderConfig` 或 `AppConfig` 的 XML 序列化结构，需同步 `ConfigManager` 的兼容性
- `ImageHelper.ConvertCMvdImageToBitmap` 中 `Marshal.WriteByte` 不检查目标缓冲区边界，是潜在的内存错误源
- SDK 环境更新或 VisionMaster 安装时会向 GAC 注册旧版 SDK DLL，导致运行时加载的 DLL 版本与编译时引用不符。症状为 `MissingMethodException: ..ctor(Boolean)`。使用 `gacutil /u` 卸载、`gacutil /i` 安装正确版本

## 代码风格

- 无显式风格指南。现有代码使用 C# 7.3、`var`、expression-bodied 成员，无 nullable 注解
- 所有注释使用中文（保持一致性）
- 对于 SDK 类型优先使用 `try/finally` + `SafeDispose()` 而非 `using` 块（防止双重 finalize）

## 无测试 / 无 CI / 无 lint

本仓库无单元测试、CI 配置或代码风格检查。手动测试为主。

## 调试诊断记录：预处理表单崩溃 (2026-06-26)

### 诊断结论：SDK 内部资源限制

三次诊断测试排除了 disposal 和 finalization 为根因：

| 测试 | SafeDispose 行为 | 崩溃位置 | 崩溃时机 |
|---|---|---|---|
| 原始代码 (`using`) | 正常 Dispose | ColorConvert.Clone | Run #12 |
| Dispose + SuppressFinalize | Dispose 后抑制 finalizer | 各处 | Run #12-13 |
| 仅 SuppressFinalize（不 Dispose） | 跳过 Dispose，抑制 finalizer | SharpenImage.Run | Run #12 |

所有策略在 **Run #12 左右** 稳定崩溃，**disposal 策略不影响崩溃时机**。
崩溃位置无规律（ColorConvert/Preprocess入口/SharpenImage轮换出现）。

### 根因分析

崩溃为 `FatalExecutionEngineError 0xc0000005`（CLR 内部访问违规），特征：

1. **确定性运行次数**：~12 次 pipeline 后必崩（变异性 ≤2 次）
2. **崩溃位置非确定性**：每次在不同的 SDK 调用处崩溃（Clone、Run、不同工具类型）
3. **与 disposal 策略无关**：无论是否 Dispose、是否 SuppressFinalize，均在相同次数范围崩溃
4. **CLR 内部崩溃**：不是托管异常，是 `FatalExecutionEngineError`

这符合 **SDK 内部资源表溢出** 的特征：

- 海康 MVDAlgorithmSDK 维护一个固定大小的内部对象表用于跟踪所有 COM 对象
- 每次 pipeline 运行创建 ~40-50 个 COM 对象（8 个工具 × 每工具 5+ 中间 RCW + 图像克隆）
- 约 12 次运行后创建 ~500 个对象，超过内部表限制（推测 256-512 项）
- 后续 SDK 调用在已损坏/溢出的表中查找对象 → 无效指针 → `0xc0000005`
- 崩溃位置取决于哪次内部表操作先碰到损坏的条目

### 已验证排除的原因

- ❌ **Double-free（finalizer 二次释放）**：仅 SuppressFinalize（不 Dispose）仍崩溃
- ❌ **RCW 临时对象 finalizer**：SuppressToolResultFinalizers 抑制全部临时 RCW 后仍崩溃
- ❌ **管线调用顺序**：首次重构调整顺序后仍崩溃
- ❌ **内存泄漏**：泄漏应导致 OOM，而非固定运行次数的 AV

### 可能的内存错误

尽管 SDK 自身极可能有内部 bug，也存在少量我们代码的错误可能性：

1. `ImageHelper.ConvertCMvdImageToBitmap` 中 `Marshal.WriteByte` 不检查目标缓冲区边界
2. `CMvdImage` 的 `.Clone()` 可能为浅拷贝，共享原生缓冲区 → 一处释放影响全局
3. SDK 内部使用 `malloc`/`new` 分配内存后未正确初始化 → 条件性崩溃

### 保留的修复（不回退）

- 布局修复：滤波/锐化/二值化每行独立 Y 行不重叠（与崩溃无关的 UI 改进）
- 抑制预览频繁触发：`_suppressPreview` + `_isProcessingPreview` + `_pendingPreview`
- `SafeDispose` + `SuppressToolResultFinalizers`（正确写法，虽不解决崩溃但仍是好实践）
