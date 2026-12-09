using Fallout.Common;
using Fallout.Common.Tools.GitVersion;
using Serilog;
using Fallout.Components;
using System.Collections.Generic;
using Fallout.Solutions;
using Fallout.Common.Tools.TestCloud;
using Fallout.Common.IO;

public class Build
    : FalloutBuild
    , IPublish
    , IHasGitVersion
    , IHasGitRepository
{
    public static int Main() => Execute<Build>();
    protected override void OnBuildCreated() => NoLogo = true;

    Target Info => _ => _
        .Description("Print information about the current state of the environment")
        .Executes(() =>
        {
            Log.Information("GitVersion: {0}", (this as IHasGitVersion).Versioning.FullSemVer);
            Log.Information("NugetVersion: {0}", (this as IHasGitVersion).Versioning.NuGetVersion);
            Log.Information("NugetVersionV2: {0}", (this as IHasGitVersion).Versioning.NuGetVersionV2);
        })
    ;

    public IEnumerable<AbsolutePath> PushPackageFiles => [
        (this as IPack).PackagesDirectory / "Nuka.Cola.nupkg"
    ];

    [Secret, Parameter] string GithubNuGetApiKey;

    public IEnumerable<PublishTarget> PublishTargets => [
        new() {
            Name = "NugetOrg",
            Source = "https://api.nuget.org/v3/index.json",
            ApiKey = (this as IPublish).NuGetApiKey
        },
        new() {
            Name = "Github",
            Source = "https://nuget.pkg.github.com/microdee/index.json",
            ApiKey = GithubNuGetApiKey
        },
    ];

    public IEnumerable<Project> TestProjects => [];

    public Target Test => _ => _
        .Executes(() =>
        {
            Log.Debug("Fallout test targets are disabled in this build");
        })
    ;
}
