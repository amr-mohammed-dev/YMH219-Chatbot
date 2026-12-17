using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace YMH219_Chatbot
{
    public class ChatServisi
    {
        private const string Adres = "http://localhost:11434/api/chat";

        private readonly string _model;

        // HttpClient tek sefer oluşturulup tekrar kullanılır
        private static readonly HttpClient _istemci = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(120)
        };

        // Konuşma geçmişi: bağlamı korumak için tüm mesajlar burada tutulur
        private readonly List<Mesaj> _gecmis = new List<Mesaj>();

        public IReadOnlyList<Mesaj> Gecmis => _gecmis;

        public ChatServisi(string model = "llama3.2:1b", string sistemTalimati = "")
        {
            _model = model;

            // Bota rol vermek için isteğe bağlı sistem talimatı
            if (!string.IsNullOrWhiteSpace(sistemTalimati))
                _gecmis.Add(new Mesaj("system", sistemTalimati));
        }

        public async Task<string> GonderAsync(string kullaniciMesaji)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
                throw new ArgumentException("Mesaj boş olamaz.");

            _gecmis.Add(new Mesaj("user", kullaniciMesaji));

            try
            {
                // İstek gövdesi: model, tüm geçmiş ve akışsız cevap
                var govde = new
                {
                    model = _model,
                    messages = _gecmis,
                    stream = false
                };

                string json = JsonSerializer.Serialize(govde);
                using var icerik = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage cevap = await _istemci.PostAsync(Adres, icerik);
                cevap.EnsureSuccessStatusCode();

                string cevapJson = await cevap.Content.ReadAsStringAsync();

                // JSON cevabını çözümle
                using JsonDocument belge = JsonDocument.Parse(cevapJson);
                string botCevabi = belge.RootElement
                                        .GetProperty("message")
                                        .GetProperty("content")
                                        .GetString() ?? "";

                _gecmis.Add(new Mesaj("assistant", botCevabi));
                return botCevabi;
            }
            catch
            {
                // Başarısız istekte kullanıcı mesajını geçmişten çıkar
                _gecmis.RemoveAt(_gecmis.Count - 1);
                throw;
            }
        }

        public void GecmisiTemizle()
        {
            // Sistem talimatı korunur, diğer mesajlar silinir
            _gecmis.RemoveAll(m => m.Rol != "system");
        }
    }
}