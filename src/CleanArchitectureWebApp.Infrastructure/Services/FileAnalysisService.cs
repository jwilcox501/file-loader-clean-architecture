using CleanArchitectureWebApp.Application.Abstractions;
using CleanArchitectureWebApp.Domain.Entities;
using System.Buffers;
using System.Security.Cryptography;
using System.Text;

namespace CleanArchitectureWebApp.Infrastructure.Services;

internal sealed class FileAnalysisService : IFileAnalysisService
{
    public async ValueTask<FileAnalysisResult> AnalyzeAsync(Stream stream, CancellationToken cancellationToken)
    {
        using var md5 = MD5.Create();
        using var cryptoStream = new CryptoStream(Stream.Null, md5, CryptoStreamMode.Write, leaveOpen: true);
        using var headerBuffer = new MemoryStream();

        var buffer = ArrayPool<byte>.Shared.Rent(81920);
        var firstRowComplete = false;

        try
        {
            while (true)
            {
                var bytesRead = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken);

                if (bytesRead == 0)
                {
                    break;
                }

                await cryptoStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);

                if (!firstRowComplete)
                {
                    var lineEndingIndex = FindLineEnding(buffer, bytesRead);

                    if (lineEndingIndex >= 0)
                    {
                        await headerBuffer.WriteAsync(buffer.AsMemory(0, lineEndingIndex), cancellationToken);
                        firstRowComplete = true;
                    }
                    else
                    {
                        await headerBuffer.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
                    }
                }
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }

        cryptoStream.FlushFinalBlock();

        var md5Hash = Convert.ToHexStringLower(md5.Hash!);
        var firstRow = Encoding.UTF8.GetString(headerBuffer.ToArray()).TrimStart('\uFEFF').TrimEnd('\r');
        var columnHeadings = string.IsNullOrWhiteSpace(firstRow)
            ? []
            : firstRow.Split(',', StringSplitOptions.TrimEntries);

        return new FileAnalysisResult(md5Hash, columnHeadings);
    }

    private static int FindLineEnding(byte[] buffer, int length)
    {
        for (var index = 0; index < length; index++)
        {
            var current = buffer[index];

            if (current == '\n' || current == '\r')
            {
                return index;
            }
        }

        return -1;
    }
}
