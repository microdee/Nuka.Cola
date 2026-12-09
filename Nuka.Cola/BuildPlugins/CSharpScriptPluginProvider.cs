using Nuka.Cola.Search;

namespace Nuka.Cola.BuildPlugins;

/// <summary>
/// Gather build plugins defined as single file C# scripts following the
/// file name format `*.fallout.csx` or `*.nuke.csx`.
/// </summary>
public class CSharpScriptPluginProvider : IProvidePlugins
{
    public IEnumerable<IHavePlugin> GatherPlugins(BuildContext context)
        => context.Root.SearchFiles("**/*.fallout.csx")
            .Concat(context.Root.SearchFiles("**/*.nuke.csx"))
            .Select(f => new CSharpScriptPlugin
            {
                SourcePath = f
            });

    public void InitializeEngine(BuildContext context) {}
}