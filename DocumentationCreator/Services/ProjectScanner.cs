using DocumentationCreator.Models;

namespace DocumentationCreator.Services;

public class ProjectScanner
{
    private static readonly HashSet<string> ExcludedDirectories = new()
    {
        "node_modules", "bin", "obj", ".git", ".vs", ".idea",
        "target", "build", "dist", "out", "vendor", "__pycache__"
    };

    private static readonly HashSet<string> CodeExtensions = new()
    {
        ".cs", ".java", ".py", ".js", ".ts", ".jsx", ".tsx", ".go",
        ".rs", ".cpp", ".c", ".h", ".hpp", ".rb", ".php", ".swift",
        ".kt", ".scala", ".sh", ".ps1", ".sql", ".html", ".css"
    };

    public async Task<ProjectStructure> ScanProjectAsync(string rootPath)
    {
        if (!Directory.Exists(rootPath))
        {
            throw new DirectoryNotFoundException($"Directory not found: {rootPath}");
        }

        var files = new List<ProjectFile>();
        var languageDistribution = new Dictionary<string, int>();

        await Task.Run(() => ScanDirectory(rootPath, rootPath, files, languageDistribution));

        var primaryLanguage = languageDistribution.OrderByDescending(kvp => kvp.Value)
            .FirstOrDefault().Key ?? "Unknown";

        return new ProjectStructure
        {
            RootPath = rootPath,
            Files = files,
            LanguageDistribution = languageDistribution,
            PrimaryLanguage = primaryLanguage
        };
    }

    private void ScanDirectory(string rootPath, string currentPath, List<ProjectFile> files,
        Dictionary<string, int> languageDistribution)
    {
        try
        {
            // Get all files in current directory
            foreach (var filePath in Directory.GetFiles(currentPath))
            {
                var extension = Path.GetExtension(filePath);
                if (CodeExtensions.Contains(extension))
                {
                    var fileInfo = new FileInfo(filePath);
                    var language = DetectLanguage(extension);

                    files.Add(new ProjectFile
                    {
                        RelativePath = Path.GetRelativePath(rootPath, filePath),
                        FullPath = filePath,
                        Language = language,
                        SizeInBytes = fileInfo.Length
                    });

                    languageDistribution[language] = languageDistribution.GetValueOrDefault(language) + 1;
                }
            }

            // Recursively scan subdirectories
            foreach (var directory in Directory.GetDirectories(currentPath))
            {
                var dirName = Path.GetFileName(directory);
                if (!ExcludedDirectories.Contains(dirName))
                {
                    ScanDirectory(rootPath, directory, files, languageDistribution);
                }
            }
        }
        catch (UnauthorizedAccessException)
        {
            // Skip directories we don't have access to
        }
    }

    private string DetectLanguage(string extension)
    {
        return extension switch
        {
            ".cs" => "C#",
            ".java" => "Java",
            ".py" => "Python",
            ".js" => "JavaScript",
            ".ts" => "TypeScript",
            ".jsx" => "JavaScript",
            ".tsx" => "TypeScript",
            ".go" => "Go",
            ".rs" => "Rust",
            ".cpp" or ".hpp" => "C++",
            ".c" or ".h" => "C",
            ".rb" => "Ruby",
            ".php" => "PHP",
            ".swift" => "Swift",
            ".kt" => "Kotlin",
            ".scala" => "Scala",
            ".sh" => "Shell",
            ".ps1" => "PowerShell",
            ".sql" => "SQL",
            ".html" => "HTML",
            ".css" => "CSS",
            _ => "Unknown"
        };
    }
}