using Fallout.Common;
using Serilog;

namespace MyProjectPlugin.Nuke;

public interface ITargetsFromProject : IFalloutBuild
{
    Target ProjectTest => _ => _
        .Executes(() =>
        {
            Log.Information(RootDirectory);
        });
}
