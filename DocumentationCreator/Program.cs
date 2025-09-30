using System.CommandLine;
using DocumentationCreator.Services;
using DocumentationCreator.Analyzers;
using DocumentationCreator.Generators;

// Load .env file if it exists
EnvFileLoader.Load();

var rootCommand = new RootCommand("DocumentationCreator - Generate comprehensive documentation for your software projects");

var pathArgument = new Argument<string>(
    name: "project-path",
    description: "The path to the project directory to analyze");

var outputOption = new Option<string>(
    aliases: new[] { "--output", "-o" },
    description: "Output directory for generated documentation",
    getDefaultValue: () => "./docs");

var apiKeyOption = new Option<string>(
    aliases: new[] { "--api-key", "-k" },
    description: "Anthropic API key (or set ANTHROPIC_API_KEY in .env file or environment variable)");

rootCommand.AddArgument(pathArgument);
rootCommand.AddOption(outputOption);
rootCommand.AddOption(apiKeyOption);

rootCommand.SetHandler(async (string projectPath, string output, string apiKey) =>
{
    try
    {
        // Get API key from argument, environment variable, or .env file
        var key = apiKey ?? Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");
        if (string.IsNullOrEmpty(key))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Error: API key is required.");
            Console.WriteLine("  Option 1: Create a .env file with ANTHROPIC_API_KEY=your_key");
            Console.WriteLine("  Option 2: Set ANTHROPIC_API_KEY environment variable");
            Console.WriteLine("  Option 3: Use --api-key argument");
            Console.ResetColor();
            Environment.Exit(1);
            return;
        }

        Console.WriteLine("DocumentationCreator");
        Console.WriteLine("===================\n");

        // Step 1: Scan project
        Console.WriteLine($"📂 Scanning project: {projectPath}");
        var scanner = new ProjectScanner();
        var project = await scanner.ScanProjectAsync(projectPath);

        Console.WriteLine($"✓ Found {project.Files.Count} files");
        Console.WriteLine($"  Primary Language: {project.PrimaryLanguage}");
        Console.WriteLine($"  Languages: {string.Join(", ", project.LanguageDistribution.Select(kvp => $"{kvp.Key} ({kvp.Value})"))}");

        // Step 2: Analyze code
        Console.WriteLine("\n🔍 Analyzing code structure...");
        var analyzer = new BasicCodeAnalyzer();
        var analysis = await analyzer.AnalyzeProjectAsync(project);

        Console.WriteLine($"✓ Found {analysis.Classes.Count} classes");
        Console.WriteLine($"✓ Found {analysis.Methods.Count} methods");
        Console.WriteLine($"✓ Found {analysis.Interfaces.Count} interfaces");

        // Step 3: Generate documentation using Claude
        Console.WriteLine("\n🤖 Generating documentation with Claude AI...");
        var claudeService = new ClaudeAnalysisService(key);

        Console.WriteLine("  Generating technical documentation...");
        var technicalDoc = await claudeService.GenerateTechnicalDocumentationAsync(project, analysis);

        Console.WriteLine("  Generating sales documentation...");
        var salesDoc = await claudeService.GenerateSalesDocumentationAsync(project, analysis);

        // Step 4: Save documentation
        Console.WriteLine("\n💾 Saving documentation...");
        var generator = new DocumentationGenerator();

        var technicalWithMetadata = generator.WrapWithMetadata(technicalDoc, "Technical Documentation", project);
        var salesWithMetadata = generator.WrapWithMetadata(salesDoc, "Sales Documentation", project);

        await generator.SaveDocumentationAsync(output, technicalWithMetadata, salesWithMetadata);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n✨ Documentation generation complete!");
        Console.ResetColor();
    }
    catch (DirectoryNotFoundException ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Error: {ex.Message}");
        Console.ResetColor();
        Environment.Exit(1);
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Error: {ex.Message}");
        Console.WriteLine($"Stack Trace: {ex.StackTrace}");
        Console.ResetColor();
        Environment.Exit(1);
    }
}, pathArgument, outputOption, apiKeyOption);

return await rootCommand.InvokeAsync(args);