using CleanArchitectureWebApp.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitectureWebApp.WebApp.Controllers;

[ApiController]
[Route("api/file-download")]
public sealed class FileDownloadController(IFileAnalysisService fileAnalysisService) : ControllerBase
{
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<FileDownloadResponse>> Post(IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            ModelState.AddModelError(nameof(file), "The uploaded file must not be empty.");
            return ValidationProblem(ModelState);
        }

        if (!IsTextFile(file))
        {
            ModelState.AddModelError(nameof(file), "Only text files are supported.");
            return ValidationProblem(ModelState);
        }

        await using var stream = file.OpenReadStream();
        var analysis = await fileAnalysisService.AnalyzeAsync(stream, cancellationToken);

        return Ok(new FileDownloadResponse(analysis.Md5Hash, analysis.ColumnHeadings));
    }

    private static bool IsTextFile(IFormFile file)
    {
        if (file.ContentType.StartsWith("text/", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return string.Equals(Path.GetExtension(file.FileName), ".txt", StringComparison.OrdinalIgnoreCase);
    }

    public sealed record FileDownloadResponse(string Md5Hash, string[] ColumnHeadings);
}
