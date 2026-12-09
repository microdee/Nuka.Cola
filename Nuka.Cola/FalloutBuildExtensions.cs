using System.Runtime.CompilerServices;
using Fallout.Common;
using Fallout.Common.IO;

namespace Nuka.Cola;

public static class FalloutBuildExtensions
{
    /// <summary>
    /// Use this to get the containing folder of the current/calling script file
    /// </summary>
    public static AbsolutePath ScriptFolder(this IFalloutBuild self, [CallerFilePath] string? script = null)
        => ((AbsolutePath) script!).Parent;
}