

namespace Scribo.Core.Models
{
    public record PreparedAudioResult(IReadOnlyList<string> FilePaths, string? TempDirectoryPath);
}
