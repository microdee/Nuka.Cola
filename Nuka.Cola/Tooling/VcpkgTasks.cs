using Fallout.Common;
using Fallout.Common.IO;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.Git;
using Serilog;

namespace Nuka.Cola.Tooling;

/// <summary>
/// Wrapper class for VCPKG a C++ package manager by Microsoft
/// </summary>
public class VcpkgTasks
{
    /// <summary>
    /// Set this property if your project already has an instance of VCPKG placed somewhere inside the project
    /// </summary>
    public static AbsolutePath? VcpkgPathOverride { private get; set; }

    /// <summary>
    /// Path to a place where a local VCPKG instance can be found / should be set up.
    /// </summary>
    public static AbsolutePath VcpkgPathInProject => VcpkgPathOverride ?? FalloutBuild.TemporaryDirectory / "vcpkg";

    internal static void Setup()
    {
        VcpkgPathInProject.CreateOrCleanDirectory();
        GitTasks.Git($"clone --recurse-submodules https://github.com/microsoft/vcpkg.git {VcpkgPathInProject}");

        var bootstrapPath = EnvironmentInfo.Platform == PlatformFamily.Windows
            ? VcpkgPathInProject / "bootstrap-vcpkg.bat"
            : VcpkgPathInProject / "bootstrap-vcpkg.sh";

        ToolResolver.GetTool(bootstrapPath)("-disableMetrics");
    }

    /// <summary>
    /// Get an instance of VCPKG or an error if setup has failed.
    /// </summary>
    public static ValueOrError<ToolEx> EnsureVcpkg { get
    {
        var vcpkgPath = EnvironmentInfo.Platform == PlatformFamily.Windows
            ? VcpkgPathInProject / "vcpkg.exe"
            : VcpkgPathInProject / "vcpkg";

        if (vcpkgPath.FileExists())
            return ToolExResolver.GetTool(vcpkgPath);
            
        Log.Warning("Installing VCPKG for this project in {0}", VcpkgPathInProject);
        Setup();
        return ToolExResolver.GetTool(vcpkgPath);
    }}

    /// <summary>
    /// Get an instance of VCPKG. It throws an exception if setup has failed.
    /// </summary>
    public static ToolEx Vcpkg => EnsureVcpkg.Get();
}
