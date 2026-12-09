using Nuka.Cola.Search;

namespace Nuka.Cola.BuildPlugins;

/// <summary>
/// Gather build plugins defined as a .NET project following the
/// file name format `*.Fallout.csproj` or `*.Nuke.csproj`. Currently only C# is supported
/// as only C# can declare default interface member implementations.
/// </summary>
public class DotnetProjectPluginProvider : IProvidePlugins
{
    public IEnumerable<IHavePlugin> GatherPlugins(BuildContext context)
        => context.Root.SearchFiles("**/*.fallout.csproj")
            .Concat(context.Root.SearchFiles("**/*.Nuke.csproj"))
            .Select(f => new DotnetProjectPlugin
            {
                SourcePath = f
            });

    public void InitializeEngine(BuildContext context) {}
}