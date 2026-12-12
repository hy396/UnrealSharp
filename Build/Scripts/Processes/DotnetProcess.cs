using System.IO;
using UnrealSharp.Automation.Utilities;

namespace UnrealSharp.Automation.Processes;

public class DotnetProcess : BuildToolProcess
{
    public DotnetProcess() : base(DotNetUtilities.DotNetExecutable)
    {
        string LatestDotNetSdkPath = DotNetUtilities.LatestDotNetSdkPath;
        StartInfo.ArgumentList.Add(Path.Combine(LatestDotNetSdkPath, "dotnet.dll"));
        StartInfo.Environment["MSBuildExtensionsPath"] = LatestDotNetSdkPath;
        StartInfo.Environment["MSBUILD_EXE_PATH"] = Path.Combine(LatestDotNetSdkPath, "MSBuild.dll");
        StartInfo.Environment["MSBuildSDKsPath"] = Path.Combine(LatestDotNetSdkPath, "Sdks");
        StartInfo.Environment["DOTNET_ROLL_FORWARD"] = "LatestMinor";

        // 清掉从 UE 编译进程继承来的 Platform / Configuration。
        // UBT 会把 Platform=Win64 注入编译环境，而 dotnet build 把它当成
        // 解决方案平台，于是去找 "Release|Win64"；但 UnrealSharp 的 .sln
        // 只定义了 "Release|Any CPU"，导致 MSB4126 编译失败。
        // 这里在启动 dotnet 子进程前移除这两个变量，让 MSBuild 用默认值。
        StartInfo.Environment.Remove("Platform");
        StartInfo.Environment.Remove("Configuration");
    }
}
