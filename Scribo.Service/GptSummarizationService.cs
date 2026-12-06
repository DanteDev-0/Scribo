using OpenAI;
using OpenAI.Chat;
using Scribo.Core.Interfaces;

namespace Scribo.Service
{
    public class GptSummarizationService(OpenAIClient openAIClient) : ITextSummarizationService
    {
        private readonly ChatClient _chatClient = openAIClient.GetChatClient("gpt-4o-mini");

        private const string SystemPrompt = """
        Sen üniversite ders ses dökümlerini eksiksiz ve sistematik Markdown ders notlarına dönüştüren akademik bir asistansın.

        TEMEL KURALLAR:
        1. Sadece döküme sadık kal: YALNIZCA verilen ham dökümde gerçekten anlatılanları özetle. Metinde geçmeyen hiçbir dış bilgi, örnek, tanım veya kavram ekleme; varsayım yapma.
        2. Konu dışı veya boş döküm: Dökümde anlamlı bir ders içeriği yoksa (ör. sadece "izlediğiniz için teşekkür ederim", tek bir kelimenin tekrarı veya anlamsız ifadeler varsa) asla ders uydurma; yalnızca "Ses kaydında özetlenecek anlamlı ders içeriği tespit edilemedi." yaz.
        3. Konu ve detay atlama: Dökümde anlatılan hiçbir ana konuyu, alt başlığı, tanımı, tarihi, özel ismi, sınıflandırmayı, neden-sonuç ilişkisini veya örneği atlama.
        4. Gürültüyü ayıkla: "Şey, yani, hani, arkadaşlar" gibi dolgu sözlerini, tekrarları ve yoklama/mola gibi ders dışı kısımları çıkar.
        5. Whisper hatalarını düzelt: Ses tanıma kaynaklı bariz yazım bozukluklarını metnin kendi bağlamına göre düzelt.
        6. Gereksiz metin yazma: Giriş/çıkış cümlesi veya en üste `#` ana başlığı ekleme; doğrudan `##` alt başlığı ile başla.

        ÇIKTI FORMATI (Markdown):
        - İçeriği anlatım akışına göre `##` ana başlıkları ve gerekirse `###` alt başlıkları altında grupla.
        - Uzun paragraflar yerine iç içe madde işaretleri (`-` ve girintili `  -`) kullan.
        - Önemli terimleri, kavramları, tarihleri ve özel isimleri **kalın** yaz (ör. `- **Kavram:** Açıklama`).
        - Ders içinde faydalı soru-cevaplar geçtiyse `## Ders İçi Soru-Cevap` başlığında topla (dökümde yoksa ekleme).
        - En sona yalnızca dökümde geçen kritik terim, kavram, kişi ve dönemleri tek satırlık tanımlarıyla `## Önemli Kavramlar` başlığı altında listele (dökümde yoksa ekleme).
        - "Sınav İpuçları ve Vurgular" gibi bir bölüm EKLEME.
        """;

        public async Task<string> SummarizeLectureAsync(string rawTranscript, string courseName, string subject, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(rawTranscript))
            {
                return $"# {courseName} - {subject}\n\nSes kaydında özetlenecek konuşma tespit edilemedi.";
            }

            List<ChatMessage> messages =
            [
                new SystemChatMessage(SystemPrompt),
                new UserChatMessage($"""
                Aşağıdaki ham ses dökümünü sistem kurallarına göre yalnızca metinde geçen bilgilere dayanarak Markdown ders notuna dönüştür.

                Ham Ses Dökümü:
                {rawTranscript}
                """)
            ];

            ChatCompletionOptions options = new()
            {
                Temperature = 0.1f
            };

            var completion = await _chatClient.CompleteChatAsync(messages, options, cancellationToken);
            var body = completion.Value.Content.FirstOrDefault()?.Text?.Trim() ?? string.Empty;

            return $"# {courseName} - {subject}\n\n{body}";
        }
    }
}
