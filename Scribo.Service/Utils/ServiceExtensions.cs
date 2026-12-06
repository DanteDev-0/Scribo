using System.Text.RegularExpressions;

namespace Scribo.Service.Utils
{
    public static class ServiceExtensions
    {
        public static string NormalizeForCompare(this string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            var normalized = text.Trim()
                .Replace('İ', 'i').Replace('I', 'i').Replace('ı', 'i')
                .Replace('Ş', 's').Replace('ş', 's')
                .Replace('Ğ', 'g').Replace('ğ', 'g')
                .Replace('Ü', 'u').Replace('ü', 'u')
                .Replace('Ö', 'o').Replace('ö', 'o')
                .Replace('Ç', 'c').Replace('ç', 'c')
                .ToLowerInvariant();

            return Regex.Replace(normalized, @"\s+", " ");
        }
    }
}
