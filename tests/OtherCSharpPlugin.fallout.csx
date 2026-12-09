#r "nuget: Fallout.Common, 10.5.0"

using Fallout.Common;
using Serilog;

public interface IOtherTargets : IFalloutBuild
{
    Target SomeOtherTarget => _ => _
        .Executes(() =>
        {
            Log.Information("foobar");
        });
}