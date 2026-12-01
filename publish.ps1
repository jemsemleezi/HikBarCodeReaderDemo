<#
.SYNOPSIS
    生成单文件发布版本：publish\<Platform>\HikBarCodeReaderDemo.exe

.DESCRIPTION
    本项目是 .NET Framework 4.7.2，不支持 .NET Core 的 PublishSingleFile。
    单文件由 Costura.Fody 在编译期把 bin 目录下所有托管依赖（海康 SDK 的 .Net 封装、
    VM.*.dll、Interop.*.dll 等）压缩嵌入主 exe 实现；MSBuild 目标 PublishSingleFile
    负责把结果复制到 publish 目录。

    注意：原生 DLL 不在 exe 内，目标机器仍需安装 MVDAlgorithmSDK / VisionMaster，
    并保持其运行时目录在 PATH 中；硬件加密狗同样是必需的。

.EXAMPLE
    .\publish.ps1

.EXAMPLE
    .\publish.ps1 -Platform x64
#>
[CmdletBinding()]
param(
    [ValidateSet('AnyCPU', 'x86', 'x64', 'ARM64')]
    [string]$Platform = 'AnyCPU'
)

$ErrorActionPreference = 'Stop'
$projectDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $projectDir 'HikBarCodeReaderDemo.csproj'
$outputDir = Join-Path $projectDir (Join-Path 'publish' $Platform)
$exeName = 'HikBarCodeReaderDemo.exe'

function Find-MSBuild {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (Test-Path $vswhere) {
        $found = & $vswhere -latest -products * -requires Microsoft.Component.MSBuild `
            -find 'MSBuild\**\Bin\MSBuild.exe' 2>$null | Select-Object -First 1
        if ($found -and (Test-Path $found)) { return $found }
    }

    $patterns = @(
        (Join-Path $env:ProgramFiles 'Microsoft Visual Studio\2022\*\MSBuild\Current\Bin\MSBuild.exe'),
        (Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\2022\*\MSBuild\Current\Bin\MSBuild.exe')
    )
    foreach ($pattern in $patterns) {
        $hit = Get-ChildItem $pattern -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($hit) { return $hit.FullName }
    }

    throw '未找到 MSBuild，请安装 Visual Studio 2022（含 .NET 桌面开发工作负载）。'
}

$msbuild = Find-MSBuild
Write-Host "MSBuild : $msbuild"
Write-Host "配置    : Release | $Platform"

# 1) 还原 Fody / Costura.Fody（PackageReference）
& $msbuild $project /t:Restore /p:Configuration=Release /p:Platform=$Platform /v:m /nologo
if ($LASTEXITCODE -ne 0) { throw 'NuGet 还原失败。' }

# 2) 编译 + 单文件发布
& $msbuild $project /t:PublishSingleFile /p:Configuration=Release /p:Platform=$Platform /v:m /nologo
if ($LASTEXITCODE -ne 0) { throw '单文件发布失败。' }

# 3) 校验产物
$exe = Join-Path $outputDir $exeName
if (-not (Test-Path $exe)) { throw "未找到发布产物：$exe" }

$extra = Get-ChildItem $outputDir -File | Where-Object { $_.Name -ne $exeName }
if ($extra) {
    Write-Warning "发布目录中存在非单文件产物：$($extra.Name -join ', ')"
}

$size = (Get-Item $exe).Length / 1KB
Write-Host ''
Write-Host ("发布完成: {0} ({1:N0} KB)" -f $exe, $size) -ForegroundColor Green
