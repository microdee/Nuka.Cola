
using System.Runtime.CompilerServices;
using Fallout.Common;
using Fallout.Common.IO;
using Nuka.Cola;
using Nuka.Cola.FolderComposition;
using System;
using Nuka.Cola.BuildPlugins;
using Serilog;
using Fallout.Common.Utilities.Collections;

[ImplicitBuildInterface]
public interface IImportTestFolders : IFalloutBuild
{
    Target ImportTestFolders => _ => _
        .Executes(() => 
        {
            var root = this.ScriptFolder();
            var target = root / "Target";

            var result = this.ImportFolders(
                new ImportOptions(Suffixes: "Test")
                , (root / "Unassuming", target)
                , (root / "FolderOnly_Origin", target)
                , (root / "WithManifest", target)
                , (root / "WithManifest" / "Both_Origin", target / "WithManifest_Individual")
                , (root / "WithManifest" / "Copy_Origin", target / "WithManifest_Individual")
                , (root / "WithManifest" / "Link_Origin", target / "WithManifest_Individual")
                , (root / "ScriptControlled", target, new ExportManifest
                {
                    Link = {
                        new() { Directory = "Private/SharedSubfolder"},
                        new() { Directory = "Public/SharedSubfolder"},
                    },
                    Copy = {
                        new() {
                            File = "**/*_Origin.*",
                            ProcessContent = true
                        }
                    }
                }, "test-export.yml")
            );

            Log.Information("--- RESULT: ---");
            result.WithFilesExpanded().ForEach(r => Log.Debug("{0} -> {1} ({2})", r.From, r.To, r.Method));
        });
}