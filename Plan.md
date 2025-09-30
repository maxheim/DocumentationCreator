High-Level Plan

This is a complex multi-phase project. Here's how we should approach it:

Phase 1: Architecture & Design

- Design the application architecture (parsing, analysis, LLM integration, documentation generation)
- Define the plugin system for language-agnostic support
- Plan the data models and abstractions

Phase 2: Core Infrastructure

- Implement file system traversal and project structure analysis
- Create language detection and parser infrastructure
- Build the abstraction layer for code analysis

Phase 3: Analysis Engine

- Implement code analyzers (classes, methods, dependencies, patterns)
- Extract features and use cases from code structure
- Build relationship mapping between components

Phase 4: LLM Integration

- Integrate with Claude API for intelligent analysis
- Implement prompt engineering for technical vs sales documentation
- Create context management for large codebases

Phase 5: Documentation Generation

- Build Markdown generators with Mermaid diagram support
- Create templates for technical documentation
- Create templates for sales documentation
- Implement output formatting and organization

How to Best Utilize Claude Code for This Project

1. Use the Task Tool for Complex Research

When you need to research how to implement specific features (like "how to parse C# code" or "best practices for Mermaid diagrams"), use the Task tool with the
general-purpose agent to do deep research while you continue working on other parts.

2. Parallel Development

Claude Code can run multiple agents in parallel. For example:
- One agent researching LLM integration patterns
- Another agent researching code parsing libraries for different languages
- You working on the core file system traversal

3. Incremental Implementation

Build and test each component independently:
- Start with a simple file walker
- Add language detection
- Gradually add parsing capabilities
- Finally integrate LLM and documentation generation

4. Use TodoWrite Tool

For a project this size, the TodoWrite tool will be essential to track progress across all phases.

Recommended Technology Stack

- CLI Framework: System.CommandLine (modern .NET CLI library)
- Configuration: Microsoft.Extensions.Configuration
- Dependency Injection: Microsoft.Extensions.DependencyInjection
- LLM Integration: Anthropic.SDK or direct HTTP client for Claude API
- Code Parsing:
    - Roslyn for C#
    - Tree-sitter bindings for multi-language support (more agnostic)
    - Or simpler: regex + AST libraries per language
- File System: Built-in System.IO with glob pattern support
- Documentation Generation: Custom Markdown builders with Mermaid.js syntax