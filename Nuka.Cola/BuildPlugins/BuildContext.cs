using Fallout.Common.IO;

namespace Nuka.Cola.BuildPlugins;

/// <summary>
/// Local paths for plugin discovery and compilation.
/// </summary>
public record class BuildContext(AbsolutePath Temporary, AbsolutePath Root);