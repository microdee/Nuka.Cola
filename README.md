<div align="center">

<img width="400px" src="docs/Images/Nuka.Cola.text.onLight.svg#gh-light-mode-only" />
<img width="400px" src="docs/Images/Nuka.Cola.text.onDark.svg#gh-dark-mode-only" />

Utilities and extensions useful for any Fallout builds.

### [Documentation](https://mcro.de/Nuka.Cola)

</div>

Name comes from Nuka Cola of the Fallout game franchise.

Highlighted features:

* [Automatically discovered build-plugins](https://mcro.de/Nuka.Cola/de/d4b/BuildPlugins.html)
* [Declarative folder-to-folder mapping (Folder composition)](https://mcro.de/Nuka.Cola/da/d82/FolderComposition.html)
* [Extensions for the `Tool` delegate](https://mcro.de/Nuka.Cola/d0/d79/ToolExtensions.html)

### This README file is now deprecated
> [!IMPORTANT]
> Documentation is migrated over to https://mcro.de/Nuka.Cola which is nicer than this readme file. This README is now deprecated and won't be updated. However external links may direct to this README file. For this reason its contents of will be kept until October 2026.

---

&nbsp;

- [Build Plugins](#build-plugins)
  - [`[ImplicitBuildInterface]` plugins](#implicitbuildinterface-plugins)
  - [`*.Fallout.csproj` C# project plugins](#falloutcsproj-c-project-plugins)
  - [Disable re-discovering plugins](#disable-re-discovering-plugins)
- [Folder Composition](#folder-composition)
  - [Regular folders](#regular-folders)
  - [Folders with export manifest](#folders-with-export-manifest)
  - [Exclude/ignore items](#excludeignore-items)
- [`Tool` extensions](#tool-extensions)
  - [Tool composition with `With` extension method](#tool-composition-with-with-extension-method)
  - [`ToolEx`](#toolex)
    - [Standard Input / Piping](#standard-input--piping)
  - [Specific tool support](#specific-tool-support)
  - [Arguments passing from user to tool](#arguments-passing-from-user-to-tool)

Name comes from Nuka Cola of the Fallout franchise.

# Build Plugins

Build plugins for Fallout is a way to implicitly share build tasks which the main build tool can pick up automatically from anywhere within the project. For components which are independent of each-other but they don't individually make a complete project, like a composition of those are expressing the resulting piece of software, it might not make sense for them to have independent full fledged Fallout context for each of them. For these scenarios Nuka.Cola provides a way to discover C# scripts or C# projects following a specific convention anywhere inside the subfolders of the project (recursively). These plugins can be then just distributed and re-used along these components.

<details><summary>Practical justification / reasoning / motivation</summary>

This is originally developed for Unreal plugins where the main project's Fallout scripts or the pre-built independently distributed build-tools shouldn't explicitly know about the plugin composition of the project they need to work on in runtime. Unreal, or other non-dotnet project models might not have the capacity or cultural acceptance to rely on a Nuget infrastructure to distribute build scripts of these independent software components, which then could be referenced by the main project. Even if that would be plausable it would still take uncomfortable extra boilerplate for each of these software components. In case of a pre-built build tool based on a Fallout build script, this is the only way I know of to have dynamically composable software component specific build scripts considered.

</details>

Build plugins are discovered before the main entry point of Fallout, if the developer uses

```CSharp
public static int Main () => Plugins.Execute<Build>(Execute);
```

<details><summary>instead of the traditional</summary>

```CSharp
public static int Main () => Execute<Build>(x => x.Compile);
```

</details>

> [!NOTE]
> * Your main Build class needs to be `public` for this to work.
> * Currently it is not yet implemented to support an explicit default target, so when Fallout is executed without arguments, it will just print the help text.

The following kinds of plugins discovered this way:

* `*.Fallout.csproj` named C# projects.
* `[ImplicitBuildInterface]` tagged interfaces in the main build.

Scripts are better when there's a single file with few targets which don't need to interact with the main build class, projects are better for more elaborate scenarios and `[ImplicitBuildInterface]` can be used when `<Compile Include="../**/*.fallout.cs" />` is specified for the build project.

In all cases build interfaces inheriting `IFalloutBuild` are picked up and their targets and parameters are added to the final Fallout build class. [Read more about Fallout build interfaces](https://docs.fallout.build/docs/sharing/build-components/) (or "Build Components" as they call it). Targets of Plugins have complete freedom to interact with the entire build graph, especially when the build graph is expressed first in a Nuget package library (like [Nuclear](https://github.com/microdee/Nuclear) already gives Unreal plugins a lot to work with).

## `[ImplicitBuildInterface]` plugins

This is simply an interface defined in your main build project. It may not seem very useful until one factors in the following addition to your build csproj:

```XML
  <ItemGroup>
    <Compile Include="../**/*.fallout.cs" />
    <Compile Include="../**/*.nuke.cs" /> <!-- backwards compatibility with Nuke -->
  </ItemGroup>
```

This means that without any further configuration one can put `.fallout.cs` files anywhere in their project and write scripts in the context of their placement. This is the easiest to configure method requiring the least bboilerplate but obviously it doesn't work on pre-built Fallout build-tools.

<details><summary>except...</summary>

if one creates a `csproj` based build plugin which sole purpose is to include source files that way. In that case the prebuilt build tool can discover `.fallout.cs` files provided when compiling the `csproj` plugin.

</details>

Example:

```CSharp
using Fallout.Common;
using Nuclear;
using Nuka.Cola;
using Serilog;

[ImplicitBuildInterface]
public interface IExtraTargets : IFalloutBuild
{
    Target TestPlugin => _ => _
        .DependentFor<UnrealBuild>(b => b.Generate)
        .Executes(() =>
        {
            Log.Information($"Hello from folder {this.ScriptFolder()}");
        });
}
```

<details><summary>Open for detailed explanation:</summary>

```CSharp
using Fallout.Common;
using Nuclear;
using Nuka.Cola;
using Serilog;

// This attribute is necessary so other optional build components wouldn't get used unexpectedly
[ImplicitBuildInterface]
// The build component interface should only declare members with default implementations
// as there's no manual way to provide those in the implementing intermediate build class.
public interface IExtraTargets : IFalloutBuild
{
    // Define your targets or parameters freely and connect them with the build graph
    // OR the developer can explicitly call them with `fallout test-plugin` in this case
    Target TestPlugin => _ => _

        // Automatically run this target before the Generate target is invoked.
        // `UnrealBuild` is a base build class providing common Unreal related targets and
        // parameters, including `Generate`.
        .DependentFor<UnrealBuild>(b => b.Generate)

        // Finally declare what this target should actually do when invoked
        .Executes(() =>
        {
            // Use this.ScriptFolder() to work with this file's location
            Log.Information($"Hello from folder {this.ScriptFolder()}");
        });
}
```

[Read more about target definitions in Fallout.](https://docs.fallout.build/docs/fundamentals/targets/)

</details>

## `*.Fallout.csproj` C# project plugins

You can put a `*.Fallout.csproj` named project anywhere and the build script using `Nuka.Cola` will pick it up. Simplest way to do it is via dotnet command line:

```
> dotnet new classlib --name MyPlugin.Fallout
```

then add `Nuka.Cola` Nuget package (and your own project's specific shared build components):

```
> cd .\MyPlugin.Fallout
> dotnet package add Nuka.Cola
```

and then you can proceed as with any other dotnet class library.

> [!NOTE]
> Unlike scripts, each C# project build plugin needs to be named uniquely in one project.

## Disable re-discovering plugins

Building plugins can take a long time, and if Fallout is run repeatedly this can get worse pretty quickly. For this reason if `REUSE_COMPILED` environment variable is set to 1 or `--ReuseCompiled` is present in command line arguments, plugins are only re-built / re-discovered the first time they're needed. Consecutive runs assume that nothing is changed.

This is useful for CI runs or when Fallout is run frequently locally.

# Folder Composition

There are cases when one project needs to compose from one pre-existing rigid folder structure of one dependency to another rigid folder structure of the current project. For scenarios like this Nuka.Cola provides `ImportFolder` build class extension method which will copy/link the target folder and its contents according to some instructions expressed by either a YAML manifest file (by default `export.yml`) in the imported folder or provided explicitly to the `ImportFolder` extension method.

For example the following target:

```CSharp
[ImplicitBuildInterface]
public interface IImportTestFolders : IFalloutBuild
{
    Target ImportTestFolders => _ => _
        .Executes(() => 
        {
            var root = this.ScriptFolder();
            var target = root / "Target";
            var thirdparty = root / "ThirdParty";

            this.ImportFolders(
                new ImportOptions(Suffixes: "Test")
                , (thirdparty / "Unassuming", target)
                , (thirdparty / "FolderOnly_Origin", target)
                , (thirdparty / "WithManifest" / "Both_Origin", target / "WithManifest")
                , (thirdparty / "WithManifest" / "Copy_Origin", target / "WithManifest")
                , (thirdparty / "WithManifest" / "Link_Origin", target / "WithManifest")
            );
        });
}
```

will process/import the file/folder structure on the left to the file/folder structure on the right.

```
ThirdParty                                  ->  Target
├───FolderOnly_Origin                       ->  ├───FolderOnly_Test <symlink>
│       SomeFile_B.txt                          │       *
├───Unassuming                              ->  ├───Unassuming <symlink>
│       SomeFile_A.txt                          │       *
└───WithManifest                            ->  └───WithManifest
    ├───Both_Origin                         ->      ├───Both_Test
    │   │   export.yml                              │   │   -
    │   │   SomeModule_Origin.build.txt     ->      │   │   SomeModule_Test.build.txt
    │   ├───ExcludedFolder                          │   │   -
    │   │       SomeFile_Excluded.txt               │   │       -
    │   ├───Private                         ->      │   ├───Private
    │   │   │   ModuleFile_Origin.cpp.txt   ->      │   │   │   ModuleFile_Test.cpp.txt
    │   │   └───SharedSubfolder             ->      │   │   └───SharedSubfolder <symlink>
    │   │           SomeFile.cpp.txt                │   │           *
    │   └───Public                          ->      │   └───Public
    │       └───SharedSubfolder             ->      │       └───SharedSubfolder <symlink>
    │               SomeFile.h.txt                  │               *
    ├───Copy_Origin                         ->      ├───Copy_Test
    │   │   export.yml                              │   │   -
    │   ├───Foo                             ->      │   ├───Foo
    │   │   │   Foo.bar                     ->      │   │   │   Foo.bar
    │   │   └───Bar_Origin                  ->      │   │   └───Bar_Test
    │   │           A.txt                   ->      │   │           A.txt
    │   └───Wizzard                         ->      │   └───Wizzard
    │       │   B.txt                       ->      │       │   B.txt
    │       └───Ech                         ->      │       └───Ech_Test
    │               C_Origin.txt            ->      │               C_Test.txt
    └───Link_Origin                         ->      └───Link_Test
        │   export.yml                                  │   -
        ├───Foo                             ->          ├───Foo
        │   │   Foo.bar                     ->          │   │   Foo.bar
        │   └───Bar_Origin                  ->          │   └───Bar_Test <symlink>
        │           A.txt                               │           *
        └───Wizzard                         ->          └───Wizzard
            │   B_Origin.txt                ->              │   B_Test.txt <symlink>
            └───Ech_Origin                  ->              └───Ech_Test
                    C_Origin.txt            ->                      C_Test.txt <symlink>
```

> [!NOTE]
> The resulting file/folder structure is also controlled by the `export.yml` files which content is not explicitly spelled out here, and is discussed further below.

To break it down:

## Regular folders

A regular folder (like `Unassuming`) with no extra import instructions provided will be just symlinked.

Optionally folders and files containing a preset suffix (for example and by default `Origin` with either `_`, `.` and `:` as separators) can be replaced by another suffix chosen by the importing script (in this case `Test`). Files/Folders linked or copied will have this suffix replaced at their destination. (see `FolderOnly_Origin` -> `FolderOnly_Test`). If `Suffixes` were not specified in `ImportOptions` or if `ImportOptions` is not provided at all, suffix processing is skipped.

## Folders with export manifest

Folders can dictate the intricacies of how they're shared this way with a simple YAML manifest file (by default called `export.yml` but this can be changed). For example the one in `Both_Test` does

```yaml
link:
  - dir: Private/SharedSubfolder          # Simply link single subfolder at destination maintaining structure
  - dir: Public/SharedSubfolder           # Simply link single subfolder at destination maintaining structure
  - dir: Some/Deep/Folder/For/Some/Reason # Map a deep folder structure into a singular level
    as: MyNiceFolder
copy:
  - file: "**/*_Origin.*" # Individually and recursively copy every file with a suffix "_Origin" maintaining subfolder structure
    procContent: true     # also replace [_.:]Origin suffixes in the content of files (controlled by the importer)
```

Linking folders is straightforward and globbable. If suffixes are provided target folders and parent folders (up until export root) is processed for suffixes at destination same as when copying folders.

When linking files, globbed files are individually symlinked, optionally with suffix processing on file/folder name.

Copying folders recursively have the same folder name processing but doesn't touch its contents (not even file/folder name processing)

When copying files (including when they're globbed) their content can be also processed for suffixes if `procContent` is set to true and suffixes are enabled. Copying an entire folder recursively but with all the file/folder names processed can be done by simply doing recursive globbing `-file: "MyFolder/**"`. The reasoning behind this design is suggesting performance implications, that each file is individually treated.

The destination relative path and name can also be overridden with `as:`. This works with globbing as well where the captures of `*` and `**` can be referred to as `$N` where N is the 1 based index of the wildcards. For example

```yaml
- file: Flatten/**/*.txt # Select all text files arbitrarily deep inside subfolder structure
  as: Flatten/$2.txt     # copy/link them in a singular folder referencing the second wildcard
```

Where all the files inside the recursive structure of subfolder `Flatten` is copied/linked into a single-level subfolder. `$2` in `as:` indicates it uses the second wildcard (the one at `*.txt`).

Export manifests can reference other export manifests when they're listed under `use` key the same way as copies or links are done, for example:

```yaml
use:
  - dir: Subfolder/MyDependency         # will export subfolder to destination maintaining subfolder structure
  - dir: Components/*                   # consider using all direct subfolders inside components folder
  - dir: Components/**                  # consider using all recursive subfolders inside components folder
  - dir: Components/**/*                # consider using all recursive subfolders inside components folder BUT
    as: Components/$2                   # flatten them into a single subfolder
    manifestFilePattern: flat.yml       # and use `flat.yml` as export manifests
  - dir: "**"                           # just use everything from the recursive subfolder structure which has an export.yml (by default)
  - file: Another/Dependency/stuff.yml  # use an explicit file for the manifest being imported
```

This feature is not visualized above in the folder structure figure as that's already complicated enough. Note that `copy` and `link` will not consider instructions from export manifest files, only `use` does that, and `use` will ignore every folder which doesn't have an export manifest file directly in it. This is done this way to alleviate surprises from "smart defaults".

## Exclude/ignore items

There are cases when it's easier to have an explicit rule for ignoring files/folders from a generic match, instead of composing a match for wide range of files, but the ones we want to exclude. For this reason folder composition allows to list patterns which will exclude matched paths. They can be declared for all the exported folder, or individual glob items.

```YAML
copy:
  - file: Folder/**/*   # copy everything from Folder
    not:
      - ".*/"           # except dot folders
      - "*.generated.*" # except "generated" files
  - dir: Source         # above exceptions don't apply here
not:
  - Intermediate/       # Ignore intermediate folders in all entries.
```

> [!NOTE]
> For now "ignore files" like `.gitignore` are not considered, but in the future there may be a feature which ignores files the way git does with `.gitignore` upon request. Until that time copying entries from your gitignore to `not:` fields as an array should do the same, if that is indeed the preferred behavior.

<details><summary><b>NOTE</b> about string values in YAML containing *</summary>

`*` in YAML has special meaning. Therefore string values containing `*` needs to be single or double quoted. Therefore

```YAML
copy:
  - file: **/*_Origin.* # ERROR
```

```YAML
copy:
  - file: "**/*_Origin.*" # OK
  - file: '**/*_Origin.*' # OK
```

</details>

# `Tool` extensions

Nuka.Cola comes with couple of useful extensions to Fallout's `Tool` delegate.

## Tool composition with `With` extension method

Whenever the Fallout Tooling API gives you a Tool delegate it is a clean slate, meaning you need to provide it your arguments, environment variables, how one reacts to its output etc. With the intended usage once these parameters are given to the `Tool` delegate it immediately executes the tool it represents.

However there are cases when multiple tasks with one tool requires a common set of arguments, environment variables or any other parameters `Tool` accepts. In such cases the API preferably would still provide a `Tool` delegate but the user of that API shouldn't need to repeat the boilerplate setup for that task involving the tool. The solution Nuka.Cola provides is the `With` extension method which allows to combine together the parameters `Tool` accepts but in multiple steps. See:

```CSharp
public static Tool MyTool => ToolResolver.GetPathTool("my-tool");
public static Tool MyToolMode => MyTool.With(arguments: "my-mode");
public static Tool WithMyEnvironment(this Tool tool) => tool.With(environmentVariables: SomeCommonEnvVarDictionary);

// ...

MyTool("args"); // use normally
MyToolMode("--arg value"); // yields `my-tool my-mode --arg value`
MyToolMode.WithMyEnvironment().WithSemanticLogging()("--arg value"); // excercise for the reader
```

## `ToolEx`

A reimplementation of Fallout's `Tool` with extended features. All the tool composition features are also available for `ToolEx`.

### Standard Input / Piping

Feed data into a tool via standard input:

```CSharp
ToolExResolver.GetPathTool("myTool")(input: s => s.WriteLine("Hello"));
```

The `Pipe` extension method is using this feature and 'tool composition' to allow exchange between processes comfortably, like in almost all shell environments.

```CSharp
var toolA = ToolExResolver.GetPathTool("toolA");
var toolB = ToolExResolver.GetPathTool("toolB");
var toolC = ToolExResolver.GetPathTool("toolC");

toolA("-foo bar")!
    .Pipe(toolB)("-arg 1")!
    .Pipe(toolC)("-log debug");
```

We can also easily queue up inputs via extension methods. When combining tool arguments, standard-input delegates are combined with the `+` operator which is basically queuing them one after the other.

```CSharp
// A fictitious tool which just repeats back everything until stream is closed
var parrot = ToolExResolver.GetPathTool("parrot");

parrot
    .WithInput("I'm Polly")        // Queue a single line
    .WithInput(["Hello", "World"]) // Queue multiple lines from collection of strings
    .CloseInput()                  // Polly is polite and extremely patient and they will wait for us until we indicate that we're finished
    ()!                            // Execute with no arguments
    .Pipe(parrot)()                // Repeat again.
```

Output (without additional Fallout logging):

```
I'm Polly
Hello
World
I'm Polly
Hello
World
```

Note that unlike other 'input' extension methods, `Pipe` closes the stream by default. So when used with many tools, `ClosePipe()` or `close: true` are not needed to be repeated all the time. If you want to manipulate standard input after the results of `Pipe` add `close: false` to its arguments.

## Specific tool support

Nuka.Cola comes with explicit support of some tools

* Python
* VCPKG
* XMake/XRepo
  * See `XRepoItem` for parsed package information

## Arguments passing from user to tool

In some cases a build may allow custom arguments to be passed from the user to a specific tool the build is using. Nuka.Cola has the "argument block" concept for that: at the end of the argument list for fallout the user can pass in blocks of arguments after the sequence `-->` so with the input

```
> fallout mytarget --foo bar --> extra arguments /foo --bar
```

```csharp
Arguments.GetBlock(); //-> ["extra", "arguments", "/foo", "--bar"]
```

Multiple blocks can be distinguished by name appended:

```
> fallout mytarget --foo bar -->extra extra arguments -->foo /foo --bar
```

```csharp
Arguments.GetBlock("extra"); //-> ["extra", "arguments"]
Arguments.GetBlock("foo"); //-> ["/foo", "--bar"]
```

&nbsp;

---

> [!IMPORTANT]
> Documentation is migrated over to https://mcro.de/Nuka.Cola which is nicer than this readme file. This README is now deprecated and won't be updated. However external links may direct to this README file. For this reason its contents of will be kept until October 2026.

<div align="center">

<img width="400px" src="docs/Images/Nuka.Cola.full.onLight.svg#gh-light-mode-only" />
<img width="400px" src="docs/Images/Nuka.Cola.full.onDark.svg#gh-dark-mode-only" />

</div>