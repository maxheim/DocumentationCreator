using System.Net.Http.Json;
using System.Text.Json;
using DocumentationCreator.Models;

namespace DocumentationCreator.Services;

public class ClaudeAnalysisService
{
    private readonly string _apiKey;
    private readonly HttpClient _httpClient;
    private const string ApiUrl = "https://api.anthropic.com/v1/messages";
    private const string Model = "claude-sonnet-4-5-20250929";

    public ClaudeAnalysisService(string apiKey)
    {
        _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("x-api-key", _apiKey);
        _httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
    }

    public async Task<string> GenerateTechnicalDocumentationAsync(ProjectStructure project, CodeAnalysis analysis)
    {
        var prompt = BuildTechnicalPrompt(project, analysis);
        return await CallClaudeApiAsync(prompt);
    }

    public async Task<string> GenerateSalesDocumentationAsync(ProjectStructure project, CodeAnalysis analysis)
    {
        var prompt = BuildSalesPrompt(project, analysis);
        return await CallClaudeApiAsync(prompt);
    }

    private async Task<string> CallClaudeApiAsync(string prompt)
    {
        var requestBody = new
        {
            model = Model,
            max_tokens = 4096,
            messages = new[]
            {
                new { role = "user", content = prompt }
            }
        };

        var response = await _httpClient.PostAsJsonAsync(ApiUrl, requestBody);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Claude API error: {response.StatusCode} - {error}");
        }

        var responseBody = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(responseBody);

        var content = doc.RootElement
            .GetProperty("content")[0]
            .GetProperty("text")
            .GetString();

        return content ?? "Failed to generate documentation";
    }

    private string BuildTechnicalPrompt(ProjectStructure project, CodeAnalysis analysis)
    {
        return
            $@"You are a technical documentation expert. Analyze the following software project and create comprehensive technical documentation for software developers.

Project Information:
- Root Path: {project.RootPath}
- Primary Language: {project.PrimaryLanguage}
- Total Files: {project.Files.Count}
- Language Distribution: {string.Join(", ", project.LanguageDistribution.Select(kvp => $"{kvp.Key}: {kvp.Value} files"))}

Code Analysis:
- Classes Found: {analysis.Classes.Count} ({string.Join(", ", analysis.Classes.Take(10))}{(analysis.Classes.Count > 10 ? "..." : "")})
- Methods Found: {analysis.Methods.Count} ({string.Join(", ", analysis.Methods.Take(10))}{(analysis.Methods.Count > 10 ? "..." : "")})
- Interfaces Found: {analysis.Interfaces.Count} ({string.Join(", ", analysis.Interfaces.Take(10))}{(analysis.Interfaces.Count > 10 ? "..." : "")})

Sample Files:
{string.Join("\n", project.Files.Take(20).Select(f => $"- {f.RelativePath} ({f.Language})"))}

Please create technical documentation that includes:

1. **Architecture Overview**: Describe the overall architecture and design patterns used
2. **Core Components**: Detail the main classes, modules, and their responsibilities
3. **Features**: List and explain the key features with technical implementation details
4. **Use Cases**: Provide detailed use cases with code examples
5. **Data Flow**: Create Mermaid diagrams to show data flow and component interactions
6. **API/Public Interfaces**: Document public APIs or interfaces

Use Mermaid syntax for diagrams (flowchart, class diagram, sequence diagram as appropriate).
Format the output in Markdown with proper headings and code blocks.";
    }

    private string BuildSalesPrompt(ProjectStructure project, CodeAnalysis analysis)
    {
        return
            $@"You are a sales documentation expert. Analyze the following software project and create compelling sales documentation that helps sales teams understand and sell this product.

Project Information:
- Primary Language: {project.PrimaryLanguage}
- Total Files: {project.Files.Count}
- Project Scope: {string.Join(", ", project.LanguageDistribution.Select(kvp => $"{kvp.Key}"))}

Code Analysis:
- Components: {analysis.Classes.Count} classes, {analysis.Methods.Count} methods
- Key Classes: {string.Join(", ", analysis.Classes.Take(5))}

Please create sales-focused documentation that includes:

1. **Product Overview**: A compelling summary of what this software does
2. **Key Features**: Business-focused feature descriptions (non-technical)
3. **Value Propositions**: Clear benefits and value for customers
4. **Use Cases**: Real-world scenarios where this product solves problems
5. **Target Audience**: Who should use this product and why
6. **Competitive Advantages**: What makes this solution unique
7. **Technical Capabilities** (high-level): Brief overview of technical strengths without jargon

Format as engaging, easy-to-read Markdown suitable for sales presentations.
Focus on benefits over technical details.
Use bullet points and clear sections.";
    }
}