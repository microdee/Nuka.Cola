using Fallout.Common.IO;

namespace Nuka.Cola.BuildPlugins;

public class ImplicitBuildInterfacePlugin : IHavePlugin
{
    public List<Importable> Interfaces { init; get; } = new();
    public IEnumerable<Importable> BuildInterfaces => Interfaces;

    public AbsolutePath SourcePath => (AbsolutePath) $"\\\\{nameof(ImplicitBuildInterfacePlugin)}";

    public void Compile(BuildContext context) {}
}