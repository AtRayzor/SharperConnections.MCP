#!/usr/bin/env dotnet

#:property LangVersion=preview
#:property Nullable=enable
#:property TreatWarningsAsErrors=true
#:property NoWarn=IL2026;IL3050
#:package System.CommandLine@2.0.0-beta6.25358.103

using System.CommandLine;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using System.Xml.Linq;

var packageActions = new BuildCommandActions();

Cli.Build.Command.SetAction(packageActions.Action);

try
{
    var result = Cli.RootCommand.Parse(args);
    await result.InvokeAsync();

    if (result.Errors is not { Count: > 0 } cliErrors)
    {
        return 0;
    }

    Console.ForegroundColor = ConsoleColor.DarkRed;

    foreach (var error in cliErrors)
    {
        Console.WriteLine(error.Message);
    }

    Console.ResetColor();

    return 1;
}
catch (Exception exc)
{
    Console.ForegroundColor = ConsoleColor.DarkRed;
    Console.WriteLine(exc.Message);
    Console.WriteLine(exc.StackTrace);
    Console.ResetColor();

    return 130;
}

static class Cli
{

    [field: AllowNull, MaybeNull]
    public static RootCommand RootCommand
    {
        get
        {
            if (field is not null)
            {
                return field;
            }

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Creating root command...");
            field = new RootCommand("Package Manager");
            Console.WriteLine("Adding subcommands...");
            field.Subcommands.Add(Build.Command);
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Subcommands added.");
            Console.ResetColor();


            return field;
        }

    }

    public static class Build
    {

        [field: AllowNull, MaybeNull]
        public static Command Command
        {
            get
            {
                if (field is not null)
                {
                    return field;
                }

                field = new Command("build", "Build project");
                field.Options.Add(ProjectOption);
                field.Options.Add(OutputOption);
                field.Options.Add(SetVersion);
                field.Options.Add(RollForwardVersionOption);
                field.Options.Add(NuspecFile);

                return field;
            }
        }

        public static Option<string?> SetVersion { get; } =
        new Option<string?>("--set-version", "-s")
        {
            Description = "The version to apply to the package"
        };

        public static Option<string> OutputOption { get; } =
            new Option<string>("--output", "-o")
            {
                Description = "The output directory for the package.",
                DefaultValueFactory = _ => "../bld"
            };

        public static Option<string> RollForwardVersionOption { get; } =
            new Option<string>("--roll-forward-on", "-r")
            {
                Description = "Roll forward version",
                DefaultValueFactory = _ => "patch",
            };

        public static Option<string?> NuspecFile { get; } =
            new Option<string?>("--nuspec-file", "-n")
            {
                Description = "The .nuspec file to write the project output paths to."
            }; 

        public static Option<string?> ProjectOption { get; } = new Option<string?>("--project", "-p")
        {
            Description = "Create a package for a project.",
        };

    }


    public static class Nuspec
    {
        [field: AllowNull, MaybeNull]
        public static Command Command
        {
            get
            {
                if (field is not null)
                {
                    return field;
                }

                field = new Command("nuspec", "Manage .nuspec files");

                return field;
            }
        }

    }

    public static Option<string?> SuffixOption { get; } = new Option<string?>("--suffix", "-s")
    {
        Description = "The suffix to be added to the base package name for the package build.",
    };
}

sealed partial class BuildCommandActions
{

    [field: AllowNull, MaybeNull]
    private BuildCommandState State
    {
        get => field ??= new();
        set;
    }

    public async Task<int> Action(ParseResult parseResult, CancellationToken ct)
    {
        GetProcjectOption(parseResult);
        GetOutputOption(parseResult);
        GetSetVersionOption(parseResult);

        var nuspecPath = parseResult.GetValue(Cli.Build.NuspecFile);

        var nuspecDocument = nuspecPath is not null
            ? NuspecDocument.Load(nuspecPath)
            : null;

        var propsDoc = State.DirectoryProps
            ?? MsBuildDocument.Load("../src/Directory.Build.props");

        var targetFramework = propsDoc.GetPropertyValue<string>("TargetFramework")
            ?? "net10.0";

        if (
            State is not
            {
                OutputPath: { } outputDir,
            }
        )
        {
            return 1;
        }

        var version = State.Version ?? "1.0.0-alpha.0.0.1";

        if (State is not { ProjectName: { } projectName, ProjectPath: { } projectPath })
        {
            foreach (var path in Directory.GetDirectories("../src"))
            {
                var projName = path.Split('/').Last();
                var outPath = $"{outputDir}/{targetFramework}/{version}/{projName}";

                if (await RunBuildCommand(outPath, path) is > 0 and var ec)
                {
                    return ec;
                }
            }

            UpdateVersion(version, propsDoc);

            return 0;
        }

        var outputPath = $"{outputDir}/{targetFramework}/{version}/{projectName}";

        {
            if (await RunBuildCommand(outputPath, projectPath) is > 0 and var ec)
            {
                return ec;
            }
        }

        UpdateVersion(version, propsDoc);



        return 0;

        static Task<int> RunBuildCommand(string outputPath, string projectPath)
        {
            return CommandRunners
                .RunDotNetCommand(
                    "build",
                    projectPath,
                    "--artifacts-path",
                     outputPath,
                    "-c",
                    "Release",
                    "-v",
                    "q"
                );
        }

        static void UpdateVersion(string version, MsBuildDocument buildProps)
        {
            if (!buildProps.TryUpdateValue("Version", version))
            {
                Console.WriteLine("Failed to update version.");
                return;
            }

            buildProps.Write();
        }
    }

    public void GetOutputOption(ParseResult parseResult)
    {
        if (parseResult.GetValue(Cli.Build.OutputOption) is not { } outputPath)
        {
            return;
        }

        State = State with { OutputPath = outputPath };

    }

    public void GetProcjectOption(ParseResult parseResult)
    {
        if (parseResult.GetValue(Cli.Build.ProjectOption) is not { } projeName)
        {
            return;
        }

        var projectPath = $"../src/{projeName}";

        State = State with { ProjectName = projeName, ProjectPath = projectPath };
    }


    public void GetSetVersionOption(ParseResult parseResult)
    {

        var doc = MsBuildDocument.Load("../src/Directory.Build.props");
        var version = doc.GetPropertyValue<string>("Version");

        TryUpdateVersion(parseResult, ref version);

        State = State with { Version = version, DirectoryProps = doc };

        return;

        static bool TryUpdateVersion(
            ParseResult parseResult,
            ref string? version
        )
        {
            var explicitVersion = parseResult.GetValue(Cli.Build.SetVersion);
            var rollForward = parseResult.GetValue(Cli.Build.RollForwardVersionOption);

            switch (explicitVersion, rollForward)
            {
                case (not null, _):
                    {
                        version = explicitVersion;
                        return true;
                    }
                case (_, not null):
                    {
                        version = ResolveVersion(rollForward, version);

                        return version is not null;
                    }
                default:
                    {
                        return false;
                    }
            }

            static string? ResolveVersion(string rollForward, string? current)
            {
                if (current is null)
                {
                    return current;
                }

                var match = ParseVersionRegex.Match(current);

                if (
                    match.Groups["major"] is not { Value: { } maj }
                    || match.Groups["minor"] is not { Value: { } min }
                    || match.Groups["patch"] is not { Value: { } pat }
                )
                {
                    return null;
                }

                // Console.WriteLine(maj);

                var major = int.Parse(maj);
                var minor = int.Parse(min);
                var patch = int.Parse(pat);


                switch (rollForward.ToLowerInvariant())
                {
                    case "major":
                        major++;
                        minor = 0;
                        patch = 0;
                        break;
                    case "minor":
                        minor++;
                        patch = 0;
                        break;
                    case "patch":
                        patch++;
                        break;
                }



                if (
                    match.Groups["primary"] is { } prim
                        && match.Groups["prerelease"] is { } pre
                )
                {
                    return $"{prim}-{pre}.{major}.{minor}.{patch}";
                }

                return $"{major}.{minor}.{patch}";
            }


        }

    }

    [GeneratedRegex(@"^(?:(?<primary>\d+\.\d+\.\d+)\-(?<prerelease>\w+)\.)?(?<major>\d+)\.(?<minor>\d+)\.(?<patch>\d+)$")]
    private static partial Regex ParseVersionRegex { get; }

    private record BuildCommandState(
        string? ProjectName = null,
        string? ProjectPath = null,
         string? OutputPath = null,
         string? Version = null,
         MsBuildDocument? DirectoryProps = null
         );
}


static class CommandRunners
{

    public static async Task<int> RunDotNetCommand(params string[] args)
    {
        if (AppContext.GetData("EntryPointFileDirectoryPath") is not string workingDir)
        {
            return 1;
        }

        var start = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = string.Join(' ', args),
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = workingDir,
        };

        using var command = new Process { StartInfo = start };
        command.Start();

        // Read output asynchronously
        var outputTask = command.StandardOutput.ReadToEndAsync();
        var errorTask = command.StandardError.ReadToEndAsync();

        await command.WaitForExitAsync();
        var output = await outputTask;
        var error = await errorTask;

        if (!string.IsNullOrWhiteSpace(output))
            Console.WriteLine(output);
        if (!string.IsNullOrWhiteSpace(error))
            Console.Error.WriteLine(error);

        return command.ExitCode;
    }
}

class MsBuildDocument
{
    private XDocument _document;
    private string _path;

    private MsBuildDocument(XDocument document, string filePath)
    {
        _document = document;
        _path = filePath;
    }

    public static MsBuildDocument Load(string path)
    {
        var doc = XDocument.Load(path);

        return new MsBuildDocument(doc, path);

    }

    public IReadOnlyList<XElement> Properties
    {
        get => GetPropertyNodes(_document.Root);
    }

    public XElement? GetPropertyElement(string name) =>
        Properties.SingleOrDefault(e => e.Name.LocalName == name);

    public T? GetPropertyValue<T>(string name) =>
        GetPropertyElement(name)?.Value is T value
         ? value
         : default;

    public bool TryUpdateValue(string name, object value)
    {

        if (GetPropertyElement(name) is not { } element)
        {

            return false;
        }

        element.SetValue(value);

        return true;
    }

    public void Write()
    {
        _document.Save(_path);
    }

    private static List<XElement> GetPropertyNodes(XElement? node)
    {



        switch (node)
        {
            case { Parent: { Name.LocalName: "PropertyGroup" } } element:
                {
                    return [element];
                }

            case { Name.LocalName: "Project" or "PropertyGroup" } element:
                {
                    return [.. element.Elements().SelectMany(GetPropertyNodes)];

                }
            default:
                {
                    return [];
                }

        }
    }
}

class NuspecDocument
{
    private XDocument _document;


    private NuspecDocument(XDocument document)
    {
        _document = document;
    }

    public static NuspecDocument Load(string filePath)
    {
        if (!filePath.EndsWith(".nuspec"))
        {
            throw new ArgumentException("The file is required to have a '.nuspec' extension.");
        }

        var stream = File.Open(filePath, FileMode.Open, FileAccess.ReadWrite);
        var doc = XDocument.Load(stream);

        return new NuspecDocument(doc);
    }

    public IReadOnlyList<XElement> GetMetadataChildElements()
    {
        // Returns all child elements inside the first <metadata> element under the root <package> element
        var metadata = _document.Root?.Element("metadata");
        if (metadata is null)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("No <metadata> element found in nuspec document.");
            Console.ResetColor();
            return new List<XElement>();
        }
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Found {metadata.Elements().Count()} child elements in <metadata>.");
        Console.ResetColor();
        return metadata.Elements().ToList();
    }

    public XElement GetMetadataChildElement(string name)
    {
        // Returns the named child element inside the first <metadata> element under the root <package> element
        var metadata = (_document.Root?.Element("metadata"))
            ?? throw new InvalidOperationException("No <metadata> element found in nuspec document.");
        var element = metadata.Element(name);
        if (element is null)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"No <{name}> element found in <metadata>.");
            Console.ResetColor();
            throw new InvalidOperationException($"No <{name}> element found in <metadata>.");
        }
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Found <{name}> element in <metadata> with value: {element.Value}");
        Console.ResetColor();
        return element;
    }

    public static IReadOnlyList<XElement> GetFileElements(XDocument? doc = null)
    {
        // Returns all <file> elements under <files> in the provided doc, or throws if null
        if (doc != null)
        {
            var filesNode = doc.Root?.Element("files");
            if (filesNode == null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No <files> element found in nuspec document.");
                Console.ResetColor();
                return new List<XElement>();
            }
            var files = filesNode.Elements("file").ToList();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Found {files.Count} <file> elements in <files>.");
            Console.ResetColor();
            return files;
        }
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("ArgumentNullException: doc is null in GetFileElements.");
        Console.ResetColor();
        throw new ArgumentNullException(nameof(doc));
    }

    public static XElement GetFileElement(XDocument? doc = null)
    {
        // Returns the first <file> element under <files> in the provided doc, or throws if null
        if (doc != null)
        {
            var filesNode = doc.Root?.Element("files");
            var fileElement = filesNode?.Element("file");
            if (fileElement is null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No <file> element found in nuspec document.");
                Console.ResetColor();
                throw new InvalidOperationException("No <file> element found in nuspec document.");
            }
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Found <file> element in <files> with src: {fileElement.Attribute("src")?.Value}, target: {fileElement.Attribute("target")?.Value}");
            Console.ResetColor();
            return fileElement;
        }
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("ArgumentNullException: doc is null in GetFileElement.");
        Console.ResetColor();
        throw new ArgumentNullException(nameof(doc));
    }

    public static void UpdateMetaDataValue(
        XDocument doc,
        string name,
        object? value,
        params XAttribute[] attributes
    )
    {
        // Updates or adds a child element <name> in <metadata> with the given value and attributes
        var metadata = (doc.Root?.Element("metadata"))
            ?? throw new InvalidOperationException("No <metadata> element found in nuspec document.");
        var element = metadata.Element(name);

        if (element == null)
        {
            element = new XElement(name, value);
            foreach (var attr in attributes)
                element.Add(attr);
            metadata.Add(element);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Added new <{name}> element to <metadata> with value: {value}");
            Console.ResetColor();
        }
        else
        {
            element.Value = value?.ToString() ?? string.Empty;
            foreach (var attr in attributes)
                element.SetAttributeValue(attr.Name, attr.Value);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Updated <{name}> element in <metadata> to value: {element.Value}");
            Console.ResetColor();
        }
    }

    public void AddOrUpdateProject(string src, string target)
    {
        // Adds or updates a <file src="..." target="..." /> in <files>
        var filesNode = _document.Root?.Element("files");
        if (filesNode == null)
        {
            filesNode = new XElement("files");
            _document.Root?.Add(filesNode);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Created new <files> element in nuspec document.");
            Console.ResetColor();
        }
        var fileElement = filesNode.Elements("file")
            .FirstOrDefault(f => f.Attribute("src")?.Value == src);
        if (fileElement == null)
        {
            fileElement = new XElement("file",
                new XAttribute("src", src),
                new XAttribute("target", target));
            filesNode.Add(fileElement);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Added new <file> element with src: {src}, target: {target}");
            Console.ResetColor();
        }
        else
        {
            fileElement.SetAttributeValue("target", target);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Updated <file> element with src: {src} to new target: {target}");
            Console.ResetColor();
        }
    }
}

sealed class State
{
    public int ExitCode { get; set; } = 0;
}