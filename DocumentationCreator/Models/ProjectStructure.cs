namespace DocumentationCreator.Models;

public record ProjectStructure
{
    public string RootPath { get; init; } = string.Empty;
    public List<ProjectFile> Files { get; init; } = new();
    public Dictionary<string, int> LanguageDistribution { get; init; } = new();
    public string PrimaryLanguage { get; init; } = "Unknown";
}

public record ProjectFile
{
    public string RelativePath { get; init; } = string.Empty;
    public string FullPath { get; init; } = string.Empty;
    public string Language { get; init; } = string.Empty;
    public long SizeInBytes { get; init; }
    public string Content { get; set; } = string.Empty;
}

public record CodeAnalysis
{
    public List<string> Classes { get; init; } = new();
    public List<string> Methods { get; init; } = new();
    public List<string> Interfaces { get; init; } = new();
    public Dictionary<string, string> Dependencies { get; init; } = new();
    public List<string> Features { get; init; } = new();
}

public record DocumentationOutput
{
    public string TechnicalDocumentation { get; init; } = string.Empty;
    public string SalesDocumentation { get; init; } = string.Empty;
}