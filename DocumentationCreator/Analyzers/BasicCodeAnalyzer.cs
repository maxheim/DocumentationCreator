using System.Text.RegularExpressions;
using DocumentationCreator.Models;

namespace DocumentationCreator.Analyzers;

public class BasicCodeAnalyzer
{
    public async Task<CodeAnalysis> AnalyzeProjectAsync(ProjectStructure project)
    {
        var classes = new List<string>();
        var methods = new List<string>();
        var interfaces = new List<string>();
        var dependencies = new Dictionary<string, string>();

        // Read content for important files (limit to reasonable size)
        var filesToAnalyze = project.Files
            .Where(f => f.SizeInBytes < 1_000_000) // Skip files larger than 1MB
            .Take(100) // Limit to first 100 files for prototype
            .ToList();

        foreach (var file in filesToAnalyze)
        {
            try
            {
                file.Content = await File.ReadAllTextAsync(file.FullPath);

                // Basic pattern matching based on language
                switch (file.Language)
                {
                    case "C#":
                        ExtractCSharpPatterns(file.Content, classes, methods, interfaces);
                        break;
                    case "Java":
                        ExtractJavaPatterns(file.Content, classes, methods, interfaces);
                        break;
                    case "Python":
                        ExtractPythonPatterns(file.Content, classes, methods);
                        break;
                    case "JavaScript":
                    case "TypeScript":
                        ExtractJavaScriptPatterns(file.Content, classes, methods);
                        break;
                }
            }
            catch (Exception)
            {
                // Skip files we can't read
            }
        }

        return new CodeAnalysis
        {
            Classes = classes.Distinct().ToList(),
            Methods = methods.Distinct().ToList(),
            Interfaces = interfaces.Distinct().ToList(),
            Dependencies = dependencies
        };
    }

    private void ExtractCSharpPatterns(string content, List<string> classes, List<string> methods, List<string> interfaces)
    {
        // Extract classes
        var classMatches = Regex.Matches(content, @"(?:public|private|internal|protected)?\s*(?:static|abstract|sealed)?\s*class\s+(\w+)");
        foreach (Match match in classMatches)
        {
            classes.Add(match.Groups[1].Value);
        }

        // Extract interfaces
        var interfaceMatches = Regex.Matches(content, @"(?:public|private|internal|protected)?\s*interface\s+(\w+)");
        foreach (Match match in interfaceMatches)
        {
            interfaces.Add(match.Groups[1].Value);
        }

        // Extract methods
        var methodMatches = Regex.Matches(content, @"(?:public|private|internal|protected)\s+(?:static|virtual|override|async)?\s*\w+\s+(\w+)\s*\(");
        foreach (Match match in methodMatches)
        {
            methods.Add(match.Groups[1].Value);
        }
    }

    private void ExtractJavaPatterns(string content, List<string> classes, List<string> methods, List<string> interfaces)
    {
        // Extract classes
        var classMatches = Regex.Matches(content, @"(?:public|private|protected)?\s*(?:static|abstract|final)?\s*class\s+(\w+)");
        foreach (Match match in classMatches)
        {
            classes.Add(match.Groups[1].Value);
        }

        // Extract interfaces
        var interfaceMatches = Regex.Matches(content, @"(?:public|private|protected)?\s*interface\s+(\w+)");
        foreach (Match match in interfaceMatches)
        {
            interfaces.Add(match.Groups[1].Value);
        }

        // Extract methods
        var methodMatches = Regex.Matches(content, @"(?:public|private|protected)\s+(?:static|final)?\s*\w+\s+(\w+)\s*\(");
        foreach (Match match in methodMatches)
        {
            methods.Add(match.Groups[1].Value);
        }
    }

    private void ExtractPythonPatterns(string content, List<string> classes, List<string> methods)
    {
        // Extract classes
        var classMatches = Regex.Matches(content, @"class\s+(\w+)");
        foreach (Match match in classMatches)
        {
            classes.Add(match.Groups[1].Value);
        }

        // Extract functions/methods
        var methodMatches = Regex.Matches(content, @"def\s+(\w+)\s*\(");
        foreach (Match match in methodMatches)
        {
            methods.Add(match.Groups[1].Value);
        }
    }

    private void ExtractJavaScriptPatterns(string content, List<string> classes, List<string> methods)
    {
        // Extract classes
        var classMatches = Regex.Matches(content, @"class\s+(\w+)");
        foreach (Match match in classMatches)
        {
            classes.Add(match.Groups[1].Value);
        }

        // Extract functions
        var functionMatches = Regex.Matches(content, @"(?:function\s+(\w+)|const\s+(\w+)\s*=\s*(?:async\s*)?\(|(\w+)\s*:\s*(?:async\s*)?\()");
        foreach (Match match in functionMatches)
        {
            var functionName = match.Groups[1].Value + match.Groups[2].Value + match.Groups[3].Value;
            if (!string.IsNullOrEmpty(functionName))
            {
                methods.Add(functionName);
            }
        }
    }
}