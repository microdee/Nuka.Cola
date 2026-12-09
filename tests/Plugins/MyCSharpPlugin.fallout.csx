#r "nuget: Fallout.Common, 10.5.0"

using Fallout.Common;
using Serilog;

public interface ITestTargets : IFalloutBuild
{
    Target PluginTest => _ => _
        .Executes(() =>
        {
            Log.Information("tadaa!");
        });
}