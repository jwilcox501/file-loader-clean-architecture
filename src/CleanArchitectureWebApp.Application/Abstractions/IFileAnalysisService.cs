using CleanArchitectureWebApp.Domain.Entities;

namespace CleanArchitectureWebApp.Application.Abstractions;

public interface IFileAnalysisService
{
    ValueTask<FileAnalysisResult> AnalyzeAsync(Stream stream, CancellationToken cancellationToken);
}
