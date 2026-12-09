
using System.Runtime.CompilerServices;
using Fallout.Common;
using Fallout.Common.IO;
using Nuka.Cola;
using Nuka.Cola.FolderComposition;
using System;
using Nuka.Cola.BuildPlugins;
using Fallout.Common.Utilities;

[ImplicitBuildInterface]
public interface IOtherLicenseRegion : IFalloutBuild
{
    Target EnsureOtherLicense => _ => _
        .Executes(() =>
        {
            this.ProcessLicenseRegion(
                this.ScriptFolder(),
                new(
                    """
                    This is another very serious license for very serious people who handle things
                    with the utmost seriousness.
                    """,
                    "David Móráasz", 2025
                ),
                new() { AllowDirectory = d => !d.ToString().ContainsOrdinalIgnoreCase("ThirdParty") }
            );
        });
}