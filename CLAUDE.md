# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

DocumentationCreator is a .NET 8.0 console application that creates comprehensive documentation for software projects. It generates two types of documentation:

1. **Technical Documentation**: Detailed feature explanations, use cases, and diagrams (Mermaid) for software developers
2. **Sales Documentation**: Feature insights and product information for sales teams

The application is designed to be language-agnostic, working with projects in any programming language.

**See Plan.md for the detailed implementation plan and development phases.**

## Build and Run Commands

### Build
```bash
dotnet build DocumentationCreator.sln
```

### Run the application
```bash
# Using dotnet run
dotnet run --project DocumentationCreator/DocumentationCreator.csproj -- <project-path> [options]

# Using the built executable
./DocumentationCreator/bin/Debug/net8.0/DocumentationCreator <project-path> [options]
```

### Usage
```bash
# Setup: Create .env file with your API key
echo "ANTHROPIC_API_KEY=your_api_key_here" > .env

# Generate documentation for a project
DocumentationCreator /path/to/project --output ./output

# Or using environment variable
export ANTHROPIC_API_KEY=your_api_key
DocumentationCreator /path/to/project --output ./output

# Or pass API key directly
DocumentationCreator /path/to/project --output ./output --api-key YOUR_API_KEY
```

### Build (specific configuration)
```bash
dotnet build DocumentationCreator.sln -c Debug
dotnet build DocumentationCreator.sln -c Release
```

### Clean
```bash
dotnet clean DocumentationCreator.sln
```

### Restore dependencies
```bash
dotnet restore DocumentationCreator.sln
```

## Docker Commands

### Build Docker image
```bash
docker compose build
```

### Run in Docker
```bash
docker compose up
```

### Build Docker image directly
```bash
docker build -t documentationcreator -f DocumentationCreator/Dockerfile .
```

## Project Structure

- **DocumentationCreator.sln**: Main solution file
- **DocumentationCreator/**: Main project directory
  - **DocumentationCreator.csproj**: Project file for .NET 8.0 console application
  - **Program.cs**: Application entry point
  - **Models/**: Data models (ProjectStructure, CodeAnalysis, etc.)
  - **Services/**: Core services (ProjectScanner, ClaudeAnalysisService, EnvFileLoader)
  - **Analyzers/**: Code analyzers (BasicCodeAnalyzer)
  - **Generators/**: Documentation generators
  - **Dockerfile**: Multi-stage Dockerfile for containerization
- **compose.yaml**: Docker Compose configuration
- **global.json**: SDK version pinning (8.0.0 with latestMinor rollForward)
- **.env.example**: Example environment file for API key
- **.gitignore**: Git ignore patterns

## Technical Details

- **Target Framework**: .NET 8.0
- **Project Type**: Console Application
- **Nullable Reference Types**: Enabled
- **Implicit Usings**: Enabled
- **Docker Target OS**: Linux