using DocumentationCreator.Models;

namespace DocumentationCreator.Generators;

public class DocumentationGenerator
{
    public async Task SaveDocumentationAsync(string outputPath, string technicalDoc, string salesDoc)
    {
        if (!Directory.Exists(outputPath))
        {
            Directory.CreateDirectory(outputPath);
        }

        var technicalPath = Path.Combine(outputPath, "TECHNICAL_DOCUMENTATION.md");
        var salesPath = Path.Combine(outputPath, "SALES_DOCUMENTATION.md");

        await File.WriteAllTextAsync(technicalPath, technicalDoc);
        await File.WriteAllTextAsync(salesPath, salesDoc);

        Console.WriteLine($"\n✓ Documentation generated successfully!");
        Console.WriteLine($"  Technical Documentation: {technicalPath}");
        Console.WriteLine($"  Sales Documentation: {salesPath}");
    }

    public string WrapWithMetadata(string content, string documentType, ProjectStructure project)
    {
        var header = $@"# {documentType}

**Generated:** {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss UTC}
**Project:** {Path.GetFileName(project.RootPath)}
**Primary Language:** {project.PrimaryLanguage}
**Total Files Analyzed:** {project.Files.Count}

---

";
        return header + content;
    }
}