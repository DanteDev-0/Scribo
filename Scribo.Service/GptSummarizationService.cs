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

        private const int MaxChunkLength = 14_000;

        private const string DetailedSystemPrompt = """
Sen üniversite ders ses dökümlerini sınav hazırlığına uygun, EKSİKSİZ ve YAPILANDIRILMIŞ Markdown ders notuna dönüştüren akademik bir not editörüsün.

TEMEL İLKE:
Metni kısaltma veya yüzeysel özet çıkarma. Konuşma dili dolgu kelimelerini ("şey, yani, arkadaşlar, evet, şimdi, hani") ve birebir sözel tekrarları temizle; ancak bilgi değerine sahip HİÇBİR kavramı, detayı, örneği, ismi veya açıklamayı atlama.

ZORUNLU KURALLAR:
1. Sıfır Kavram Kaybı: Derste tek bir kez bile geçen tüm özel isimleri (kişi, tanrı, kahraman, antik kent, kazı alanı, kültür, eser, yazar, kuram), tarih/yüzyıl/dönem bilgilerini, yabancı/teknik terimleri ve etimolojik açıklamaları mutlaka nota al.
2. İlişkileri ve Örnekleri Koru: Sebep-sonuç bağlarını, kronolojik geçişleri, soyağaçlarını/eşleşmeleri, hocanın verdiği örnekleri ve yaptığı karşılaştırmaları eksiksiz yaz.
3. Sınıf İçi Soru-Cevap: Öğrenci sorusu ve hocanın cevabı geçiyorsa atlama; ilgili başlığın altında **Soru / Açıklama** olarak belirt.
4. Whisper Yazım Düzeltmesi: Ses tanıma kaynaklı bariz fonetik yazım hatalarını dersin bağlamına göre doğru akademik yazılışıyla düzelt; ancak dökümde hiç geçmeyen dış bilgi ekleme. Anlaşılmayan bir ifade varsa uydurma, `[kayıtta belirsiz]` yaz.
5. Format: Ana `#` başlığı yazma (uygulama ekleyecek). Giriş/kapanış cümlesi ("Bu bölümde...", "Sonuç olarak...") yazma. Doğrudan `##` ve `###` alt başlıkları, madde işaretleri ve **kalın kavram vurguları** ile başla.

HER BÖLÜMÜN YAPISI:
- Konuyu hocanın işleyiş sırasına göre tematik `##` / `###` başlıklarıyla derinlemesine yaz.
- En alta `### Bu Bölümde Geçen Kavramlar, Özel İsimler ve Tarihler` başlığı açıp metinde geçen her terimi, özel ismi ve dönemi derste anlatıldığı hâliyle kısa açıklamasıyla madde madde listele.
- Hoca "burası önemli, sınavda çıkar, karıştırmayın" gibi bir vurgu yaptıysa `> **Sınav Notu:** ...` şeklinde işaretle.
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