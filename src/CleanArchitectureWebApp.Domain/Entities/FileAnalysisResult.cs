namespace CleanArchitectureWebApp.Domain.Entities;

public sealed record FileAnalysisResult(string Md5Hash, string[] ColumnHeadings);
