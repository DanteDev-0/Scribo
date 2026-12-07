using System.Globalization;
using System.Text.RegularExpressions;

namespace Scribo.Service.Utils
{
    public static partial class TranscriptCleaner
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        [GeneratedRegex(
            @"[^.!?]*(?:izlediğiniz için teşekkür|kanalımıza abone|beğen butonuna|abone olmayı unutma|iyi seyirler|altyazı\s*m\.?\s*k)[^.!?]*[.!?]?",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
        private static partial Regex WhisperHallucinationRegex();

        public static string Clean(string rawText, int maxPhraseWords = 10, int minRepeats = 3)
        {
            if (string.IsNullOrWhiteSpace(rawText))
                return string.Empty;

            var withoutHallucinations = WhisperHallucinationRegex().Replace(rawText, " ");
            return CollapseLoops(withoutHallucinations, maxPhraseWords, minRepeats);
        }

        private static string CollapseLoops(string text, int maxPhraseWords, int minRepeats)
        {
            var tokens = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0)
                return string.Empty;

            var normalized = tokens
                .Select(t => t.Trim('.', ',', '?', '!', ';', ':', '"', '(', ')').ToLower(TrCulture))
                .ToArray();

            var output = new List<string>(tokens.Length);
            int i = 0;

            while (i < tokens.Length)
            {
                bool collapsed = false;

                for (int len = 1; len <= maxPhraseWords && i + len * minRepeats <= tokens.Length; len++)
                {
                    int repeats = 1;
                    while (i + (repeats + 1) * len <= tokens.Length)
                    {
                        bool match = true;
                        for (int k = 0; k < len; k++)
                        {
                            if (normalized[i + k] != normalized[i + repeats * len + k])
                            {
                                match = false;
                                break;
                            }
                        }

                        if (!match) break;
                        repeats++;
                    }

                    if (repeats >= minRepeats)
                    {
                        // 1 kelimelik uzun halüsinasyon döngülerini ("sanayi" x150) tamamen at,
                        // çok kelimelik ifadeleri 1 kez bırak
                        if (len > 1 || repeats < 5)
                        {
                            for (int k = 0; k < len; k++)
                                output.Add(tokens[i + k]);
                        }

                        i += repeats * len;
                        collapsed = true;
                        break;
                    }
                }

                if (!collapsed)
                {
                    output.Add(tokens[i]);
                    i++;
                }
            }

            return string.Join(' ', output);
        }
    }
}
