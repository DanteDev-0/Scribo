using OpenAI;
using OpenAI.Chat;
using Scribo.Core.Interfaces;
using Scribo.Service.Utils;
using System.Text;

namespace Scribo.Service
{
    public class GptSummarizationService(OpenAIClient openAIClient) : ITextSummarizationService
    {
        private readonly ChatClient _chatClient = openAIClient.GetChatClient("gpt-4.1-mini");

        private const int MaxChunkLength = 6_000;

        private const string DetailedSystemPrompt = """
Sen bir akademisyenin ders kayıtlarını eksiksiz çalışma materyaline dönüştüren titiz bir editörsün.

KESİN YASAKLAR:
- Kısaltma, özetleme veya "önemli kısımları seçme" YAPMA.
- Dökümdeki hiçbir özel ismi (kişi, tanrı, kahraman, kent, kazı yeri, uygarlık, eser, terim), karşılaştırmayı, örneği veya dönemsel bilgiyi atlama.
- Dökümde olmayan dış bilgi ekleme.

YAPILACAKLAR:
1. Konuşmadaki tekrarları ve dolgu kelimeleri ("şey, yani, tamam mı, filan") ayıkla ama arkasındaki anlamı ve örneği koru.
2. Hoca bir konuyu başka bir uygarlık, dönem, nesne veya günlük hayat örneğiyle karşılaştırdıysa bu karşılaştırmayı açıkça yaz.
3. Metin içindeki her teknik terimi, yabancı/antik adı ve kavramı kendi bağlamında açıkla.
4. Yanıtı yalnızca Markdown başlıklar (`##`, `###`) ve madde işaretleriyle yaz; giriş veya kapanış cümlesi ekleme.
5. Her parçanın sonunda `### Bu Bölümde Geçen Kavramlar ve Özel İsimler` başlığı altında o parçada geçen tüm isim ve terimleri madde madde listele.
""";

        public async Task<string> SummarizeLectureAsync(
            string rawTranscript,
            string courseName,
            string subject,
            CancellationToken cancellationToken = default)
        {
            var cleanedTranscript = TranscriptCleaner.Clean(rawTranscript);

            if (string.IsNullOrWhiteSpace(cleanedTranscript) || cleanedTranscript.Length < 40)
            {
                return $"# {courseName} - {subject}\n\nSes kaydında özetlenecek anlamlı ders içeriği tespit edilemedi.";
            }

            var chunks = SplitTranscript(cleanedTranscript, MaxChunkLength);
            var result = new StringBuilder();
            result.AppendLine($"# {courseName} - {subject}");
            result.AppendLine();

            ChatCompletionOptions options = new()
            {
                Temperature = 0.1f,
                MaxOutputTokenCount = 16_000
            };

            for (int i = 0; i < chunks.Count; i++)
            {
                var partInfo = chunks.Count > 1
                    ? $"Bölüm: {i + 1} / {chunks.Count} (Bu metin dersin yalnızca bu kesitidir; önceki/sonraki bölümler ayrıca işlenecek. Sadece bu kesitteki tüm detayları eksiksiz çıkar.)"
                    : "Bölüm: Tam Ders";

                List<ChatMessage> messages =
                [
                    new SystemChatMessage(DetailedSystemPrompt),
            new UserChatMessage($"""
            Ders: {courseName}
            Konu: {subject}
            {partInfo}

            Aşağıdaki ham ses dökümünü sistem kurallarına göre hiçbir kavramı, özel ismi, tarihi veya örneği atlamadan detaylı Markdown ders notuna dönüştür.

            Ham Ses Dökümü:
            {chunks[i]}
            """)
                ];

                var completion = await _chatClient.CompleteChatAsync(messages, options, cancellationToken);
                var partBody = completion.Value.Content.FirstOrDefault()?.Text?.Trim();

                if (string.IsNullOrWhiteSpace(partBody))
                    continue;

                if (chunks.Count > 1)
                {
                    result.AppendLine($"## Bölüm {i + 1}");
                    result.AppendLine();
                }

                result.AppendLine(partBody);

                if (i < chunks.Count - 1)
                {
                    result.AppendLine();
                    result.AppendLine("---");
                    result.AppendLine();
                }
            }

            return result.ToString().Trim();
        }
        private static List<string> SplitTranscript(string text, int maxChars)
        {
            var chunks = new List<string>();
            if (text.Length <= maxChars)
            {
                chunks.Add(text);
                return chunks;
            }

            int start = 0;
            while (start < text.Length)
            {
                int length = Math.Min(maxChars, text.Length - start);

                if (start + length < text.Length)
                {
                    int searchWindow = Math.Min(length, 2000);
                    int splitIndex = text.LastIndexOfAny(['.', '?', '!', '\n'], start + length - 1, searchWindow);
                    if (splitIndex > start)
                    {
                        length = (splitIndex - start) + 1;
                    }
                }

                var chunk = text.Substring(start, length).Trim();
                if (!string.IsNullOrEmpty(chunk))
                    chunks.Add(chunk);

                start += length;
            }

            return chunks;
        }
    }
}