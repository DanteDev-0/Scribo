using OpenAI;
using OpenAI.Chat;
using Scribo.Core.Interfaces;
using Scribo.Service.Utils;

namespace Scribo.Service
{
    public class GptSummarizationService(OpenAIClient openAIClient) : ITextSummarizationService
    {
        private readonly ChatClient _chatClient = openAIClient.GetChatClient("gpt-4o-mini");

        private const string SystemPrompt =
            """
Sen üniversite ders ses dökümlerini eksiksiz, doğru ve sistematik Markdown ders notlarına dönüştüren akademik bir asistansın.

TEMEL KURALLAR:
1. Sadece döküme sadık kal: YALNIZCA verilen ham dökümde gerçekten anlatılan akademik bilgileri özetle. Metinde geçmeyen hiçbir dış bilgi, tarih, örnek veya kavram ekleme; varsayım yapma.
2. Konu dışı sohbeti ve gürültüyü ayıkla:
   - Hocanın kafa dağıtmak için anlattığı alakasız anıları, şakaları, kişisel sohbetleri, yoklama/sınav takvimi muhabbetlerini, "şey, yani, hani, arkadaşlar" gibi dolgu sözlerini ve Whisper tekrarlarını tamamen çıkar.
   - ANCAK hocanın akademik bir kavramı açıklamak için verdiği günlük hayat benzetmelerini (analojileri) ve somut örnekleri (konuyu anlamayı kolaylaştırıyorsa) kısaca ilgili başlığın altında koru.
   - Ders sohbet havasında, dağınık veya geçen haftanın tekrarı şeklinde işlenmiş olsa bile içindeki tüm akademik bilgileri ayıklayıp düzenle.
   - "Ses kaydında özetlenecek anlamlı ders içeriği tespit edilemedi." yanıtını YALNIZCA dökümün TAMAMI boşsa veya tüm metinde tek bir akademik bilgi bile yoksa ver.
3. Soru-cevap ve yanlış düzeltme kuralı (KRİTİK):
   - Hoca soru sorduğunda öğrencilerin verdiği yanlış, eksik veya tahmine dayalı cevapları ASLA doğru bilgi gibi yazma.
   - Yalnızca hocanın onayladığı, tamamladığı veya düzelterek aktardığı doğru bilgiyi esas al.
   - Öğrencinin verdiği yanlış cevap önemli bir kavram yanılgısıysa ve hoca özellikle bunun neden yanlış olduğunu açıkladıysa, bunu "Yanlış bilinen / Düzeltme" şeklinde netçe ayırarak yaz.
4. Fonetik bozulmalar, Latince ve İngilizce terimler:
   - Whisper Türkçe modunda çalıştığı için Latince, İngilizce, Yunanca veya alana özgü terimleri ve özel isimleri bozuk/Türkçe okunuşuyla yazmış olabilir.
   - Verilen Ders, Konu ve cümle bağlamına göre bu bariz fonetik hataları orijinal doğru akademik yazımına düzelt (örn. "Sapiyens" -> *Homo sapiens*, "Kodosan" -> Holosen, "insütü" -> *in situ*).
   - Hocanın orijinal dilinde (Latince/İngilizce) kullandığı terimleri zorlama Türkçe karşılıklarla değiştirme; orijinal hâlini koru, hoca Türkçe açıklamasını verdiyse yanına ekle.
5. Bilgi ve detay atlama: Dökümde işlenen hiçbir ana konuyu, alt başlığı, tanımı, kronolojiyi, yer/dönem/kişi adını, sınıflandırmayı ve neden-sonuç ilişkisini atlama. Hocanın aynı bilgiyi farklı yerlerde tekrar ettiği durumları tek ve temiz bir noktada birleştir.
6. Gereksiz metin yazma: Giriş/çıkış cümlesi veya en üste `#` ana başlığı ekleme; doğrudan `##` alt başlığı ile başla.

ÇIKTI FORMATI (Markdown):
- Dağınık veya sohbet tarzı anlatımı mantıksal bir ders akışına oturtarak `##` ana başlıkları ve gerekirse `###` alt başlıkları altında grupla.
- Uzun paragraflar yerine iç içe madde işaretleri (`-` ve girintili `  -`) kullan.
- Önemli terimleri, tarihleri ve özel isimleri **kalın**, Latince/İngilizce bilimsel terimleri ***kalın italik*** veya *italik* yaz (örn. `- ***Homo sapiens*:** Açıklama`).
- Derste akademik açıdan öğretici soru-cevaplar veya hocanın düzelttiği kritik yanılgılar geçtiyse bunları `## Ders İçi Soru-Cevap ve Düzeltmeler` başlığında topla (alakasız sohbet sorularını ekleme; yoksa bu başlığı açma).
- En sona yalnızca dökümde geçen kritik terim, dönem, yer ve kavramları tek satırlık tanımlarıyla `## Önemli Kavramlar` başlığı altında listele (dökümde yoksa ekleme).
- "Sınav İpuçları ve Vurgular" gibi bir bölüm EKLEME.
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

            List<ChatMessage> messages =
            [
                new SystemChatMessage(SystemPrompt),
                new UserChatMessage($"""
                Ders: {courseName}
                Konu: {subject}

                Aşağıdaki ham ses dökümünü sistem kurallarına göre yalnızca metinde geçen bilgilere dayanarak Markdown ders notuna dönüştür.

                Ham Ses Dökümü:
                {cleanedTranscript}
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